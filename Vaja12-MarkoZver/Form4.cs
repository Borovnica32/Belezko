using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Vaja12_MarkoZver
{
    /// <summary>
    /// Form4 omogoča primerjavo dveh besedilnih datotek. Uporabnik lahko odpre dve datoteki,
    /// izvede primerjavo vrstica po vrstici, ter prikaže rezultate primerjave v dveh RichTextBoxih.
    /// </summary>
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }
        // Podatki iz prve datoteke.
        public string dat1;

        // Podatki iz druge datoteke.
        public string dat2;

        // Pot do prve datoteke.
        public string potDat1;

        // Pot do druge datoteke.
        public string potDat2;

        // Določa, ali naj bo preskočeno beleženje presledkov (whitespace) pri primerjavi.
        public bool ignoreWhitespace = false;

        /// Določa, ali naj bo preskočeno upoštevanje velikih in malih črk pri primerjavi.
        public bool ignoreCase = false;

        /// <summary>
        /// Zapre Form4.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek (v tem primeru gumb za zaprtje).</param>
        /// <param name="e">Podrobnosti dogodka.</param>
        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// Omogoči odpiranje prve datoteke in prikaže njeno pot v ustreznem besedilnem polju.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek (v tem primeru gumb za odpiranje datoteke).</param>
        /// <param name="e">Podrobnosti dogodka.</param>
        private void odpriDat1_Click(object sender, EventArgs e)
        {
            if (odpriDatDialog.ShowDialog() == DialogResult.OK)
            {
                potDat1 = odpriDatDialog.FileName;
                pathDat1.Text = potDat1;
                dat1 = File.ReadAllText(odpriDatDialog.FileName);
            }
        }

        /// <summary>
        /// Omogoči odpiranje druge datoteke in prikaže njeno pot v ustreznem besedilnem polju.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek (v tem primeru gumb za odpiranje datoteke).</param>
        /// <param name="e">Podrobnosti dogodka.</param>
        private void odpriDat2_Click(object sender, EventArgs e)
        {
            if (odpriDatDialog.ShowDialog() == DialogResult.OK)
            {
                potDat2 = odpriDatDialog.FileName;
                pathDat2.Text = potDat2;
                dat2 = File.ReadAllText(odpriDatDialog.FileName);
            }
        }

        /// <summary>
        /// Primerja vsebino obeh datotek vrstica po vrstici in prikaže rezultate v dveh RichTextBoxih.
        /// Razlike so označene z različnimi barvami.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek (v tem primeru gumb za primerjavo).</param>
        /// <param name="e">Podrobnosti dogodka.</param>
        private void btnPrimerjaj_Click(object sender, EventArgs e)
        {
            dat1 = File.ReadAllText(potDat1);
            dat2 = File.ReadAllText(potDat2);

            if (ignoreWhitespace)
            {
                dat1 = dat1.Replace(" ", "").Replace("\r\n", "\n").Trim();
                dat2 = dat2.Replace(" ", "").Replace("\r\n", "\n").Trim();
            }
            if (ignoreCase)
            {
                dat1 = dat1.ToLower();
                dat2 = dat2.ToLower();
            }

            string[] lines1 = dat1.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
            string[] lines2 = dat2.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);

            rchTxtBoxDat1.Clear();
            rchTxtBoxDat2.Clear();

            for (int i = 0; i < Math.Max(lines1.Length, lines2.Length); i++)
            {
                if (i < lines1.Length) rchTxtBoxDat1.AppendText(lines1[i] + "\n");
                if (i < lines2.Length) rchTxtBoxDat2.AppendText(lines2[i] + "\n");

                if (i >= lines1.Length || i >= lines2.Length || lines1[i] != lines2[i])
                {
                    HighlightDifference(rchTxtBoxDat1, i, Color.Red);
                    HighlightDifference(rchTxtBoxDat2, i, Color.Green);
                }
            }

            label3.Text = "Datoteka: " + Path.GetFileName(potDat1);
            label4.Text = "Datoteka: " + Path.GetFileName(potDat2);

            if (dat1 == dat2)
            {
                MessageBox.Show("Vsebini v datotekah\n" + potDat1 + "\nin\n" + potDat2 + "\nsta ENAKI.", "Primerjava", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Vsebini v datotekah\n" + potDat1 + " \nin\n" + potDat2 + "\nsta RAZLIČNI.", "Primerjava", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        /// <summary>
        /// Označi razlike v vrstici z določeno barvo.
        /// </summary>
        /// <param name="rtb">RichTextBox, kjer se bo izvedla označba.</param>
        /// <param name="lineIndex">Indeks vrstice, ki jo želimo označiti.</param>
        /// <param name="color">Barva za označbo razlike.</param>
        private void HighlightDifference(RichTextBox rtb, int lineIndex, Color color)
        {
            if (lineIndex >= 0 && lineIndex < rtb.Lines.Length)
            {
                int start = rtb.GetFirstCharIndexFromLine(lineIndex);
                if (start >= 0)
                {
                    int length = rtb.Lines[lineIndex].Length;
                    rtb.Select(start, length);
                    rtb.SelectionBackColor = color;
                }
            }
        }

        /// <summary>
        /// Počisti vsebino in ponastavi stanje Form4.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek (v tem primeru gumb za čiščenje).</param>
        /// <param name="e">Podrobnosti dogodka.</param>
        private void pbtnPocisti_Click(object sender, EventArgs e)
        {
            rchTxtBoxDat1.Text = "";
            rchTxtBoxDat2.Text = "";
            pathDat1.Text = "";
            pathDat2.Text = "";
            dat1 = null;
            dat2 = null;
            potDat1 = null;
            potDat2 = null;
        }

        /// <summary>
        /// Dogodek, ki se sproži ob nalaganju Form4. Inicializira stanje gumbov.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek (v tem primeru Form4).</param>
        /// <param name="e">Podrobnosti dogodka.</param>
        private void Form4_Load(object sender, EventArgs e)
        {
            btnPrimerjaj.Enabled = false;
        }

        /// <summary>
        /// Preveri, če sta obe datoteki izbrane, in omogoči gumb za primerjavo.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek (v tem primeru textBox za poti do datotek).</param>
        /// <param name="e">Podrobnosti dogodka.</param>
        private void preveriPot(object sender, EventArgs e)
        {
            if (pathDat1.Text == "" || pathDat2.Text == "")
            {
                btnPrimerjaj.Enabled = false;
            }
            else
            {
                btnPrimerjaj.Enabled = true;
            }
        }
    }
}
