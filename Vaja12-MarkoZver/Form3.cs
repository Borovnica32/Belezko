using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vaja12_MarkoZver
{
    /// <summary>
    /// Form3 omogoča iskanje in zamenjavo besedila v RichTextBoxu, ki je prikazan v Form1.
    /// </summary>
    public partial class Form3 : Form
    {
        /// <summary>
        /// Referenca na Form1, ki omogoča dostop do besedila v RichTextBoxu.
        /// </summary>
        private Form1 formi1;

        /// <summary>
        /// Spremlja zadnji indeks, kjer je bilo besedilo najdeno, da omogoči nadaljevanje zamenjav.
        /// </summary>
        private int zadnjiIndeks = 0;

        /// <summary>
        /// Konstruktor Form3, ki sprejme instanco Form1.
        /// </summary>
        /// <param name="form1Instance">Instanca Form1, ki jo shranimo v lokalno spremenljivko.</param>
        public Form3(Form1 form1Instance)
        {
            InitializeComponent(); // Inicializacija komponent za Form3
            formi1 = form1Instance; // Povezava z instanco Form1
        }

        /// <summary>
        /// Dogodek, ki se sproži ob spremembi besedila v textBoxu za iskanje besedila.
        /// Omogoči ali onemogoči gumbe za iskanje in zamenjavo glede na to, ali je vpisano besedilo.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek (v tem primeru textBox).</param>
        /// <param name="e">Podrobnosti dogodka.</param>
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // Omogoči gumbe le, če je vpisano iskalno besedilo.
            if (txtIskanoBesedilo.Text == "")
            {
                btnNajdiBesede.Enabled = false;
                btnZamenjaj.Enabled = false;
                btnZamenjajVse.Enabled = false;
            }
            else
            {
                btnNajdiBesede.Enabled = true;
                btnZamenjaj.Enabled = true;
                btnZamenjajVse.Enabled = true;
            }
        }

        /// <summary>
        /// Dogodek, ki se sproži ob nalaganju Form3.
        /// Inicializira gumbe za iskanje in zamenjavo kot onemogočene, dokler ni vpisano iskalno besedilo.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek (v tem primeru Form3).</param>
        /// <param name="e">Podrobnosti dogodka.</param>
        private void Form3_Load(object sender, EventArgs e)
        {
            btnNajdiBesede.Enabled = false;
            btnZamenjaj.Enabled = false;
            btnZamenjajVse.Enabled = false;
        }

        /// <summary>
        /// Dogodek, ki se sproži ob kliku na gumb za iskanje besed v besedilu RichTextBoxa.
        /// Izvede iskanje in prikaže število najdenih pojavnosti iskanega besedila.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek (v tem primeru gumb za iskanje).</param>
        /// <param name="e">Podrobnosti dogodka.</param>
        private void btnNajdiBesede_Click(object sender, EventArgs e)
        {
            // Preberemo iskano besedilo in besedilo iz RichTextBoxa v Form1.
            string iskanoBesedilo = txtIskanoBesedilo.Text;
            string belezkovoBesedilo = formi1.besediloBeleznice();
            string vzorec = $@"\b{Regex.Escape(iskanoBesedilo)}\b";
            MatchCollection zadetki = Regex.Matches(belezkovoBesedilo, vzorec);

            // Število najdenih pojavnosti.
            int najdeniVzorci = 0;

            // Če so najdeni zadetki, izpišemo število pojavnosti.
            if (zadetki.Count > 0)
            {
                foreach (Match match in zadetki)
                {
                    najdeniVzorci++;
                }

                // Prikaz sporočila s številom najdenih vzorcev.
                MessageBox.Show("Najdenih je bilo " + najdeniVzorci + " vzorcev tipa " + iskanoBesedilo + ".", "Sporočilo");
                zadnjiIndeks = 0;
            }
            else
            {
                // Če ni bilo najdenih zadetkov, prikažemo sporočilo o napaki.
                MessageBox.Show("Besedilo " + iskanoBesedilo + " ni bilo najdeno.", "Sporočilo");
                zadnjiIndeks = 0;
            }
        }

        /// <summary>
        /// Dogodek, ki se sproži ob kliku na gumb za zamenjavo enega iskanega besedila z novim.
        /// Zamenja prvo pojavnost iskanega besedila z novim besedilom.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek (v tem primeru gumb za zamenjavo).</param>
        /// <param name="e">Podrobnosti dogodka.</param>
        private void btnZamenjaj_Click(object sender, EventArgs e)
        {
            // Preberemo iskano in zamenjalno besedilo ter besedilo iz RichTextBoxa.
            string iskanoBesedilo = txtIskanoBesedilo.Text;
            string zamenjajBesedilo = txtZamenjajBesedilo.Text;
            string belezkovoBesedilo = formi1.besediloBeleznice();
            string vzorec = $@"\b{Regex.Escape(iskanoBesedilo)}\b";

            // Poiščemo naslednji zadetek, ki ustreza iskanemu besedilu.
            MatchCollection zadetki = Regex.Matches(belezkovoBesedilo, vzorec);
            if (zadetki.Count > 0 && zadnjiIndeks < zadetki.Count)
            {
                // Poiščemo naslednjo pojavnost in jo zamenjamo.
                Match match = zadetki[zadnjiIndeks];
                int startIndex = match.Index;
                int length = match.Length;

                StringBuilder sb = new StringBuilder(belezkovoBesedilo);
                sb.Remove(startIndex, length);
                sb.Insert(startIndex, zamenjajBesedilo);

                // Posodobimo besedilo v RichTextBoxu.
                formi1.posodobiBesediloBeleznice(sb.ToString());

                zadnjiIndeks++;
            }
            else
            {
                // Če ni več pojavnosti, prikažemo sporočilo.
                MessageBox.Show("Ni več pojavnosti besedila " + iskanoBesedilo + " za zamenjavo.", "Sporočilo");
                zadnjiIndeks = 0;
            }
        }

        /// <summary>
        /// Dogodek, ki se sproži ob kliku na gumb za zamenjavo vseh pojavnosti iskanega besedila.
        /// Zamenja vse pojavnosti iskanega besedila z novim besedilom.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek (v tem primeru gumb za zamenjavo vseh pojavnosti).</param>
        /// <param name="e">Podrobnosti dogodka.</param>
        private void btnZamenjajVse_Click(object sender, EventArgs e)
        {
            // Preberemo iskano in zamenjalno besedilo ter besedilo iz RichTextBoxa.
            string iskanoBesedilo = txtIskanoBesedilo.Text;
            string zamenjajBesedilo = txtZamenjajBesedilo.Text;
            string belezkovoBesedilo = formi1.besediloBeleznice();
            string vzorec = $@"\b{Regex.Escape(iskanoBesedilo)}\b";
            string novoBesedilo = Regex.Replace(belezkovoBesedilo, vzorec, zamenjajBesedilo);

            // Posodobimo besedilo v RichTextBoxu.
            formi1.posodobiBesediloBeleznice(novoBesedilo);
            MessageBox.Show("Vse pojavnosti besedila " + iskanoBesedilo + " so bile zamenjane z " + zamenjajBesedilo + ".", "Sporočilo");
        }

        /// <summary>
        /// Dogodek, ki se sproži ob kliku na gumb za zaprtje Form3.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek (v tem primeru gumb za preklic).</param>
        /// <param name="e">Podrobnosti dogodka.</param>
        private void btnPreklici_Click(object sender, EventArgs e)
        {
            this.Close(); // Zapre Form3
        }
    }
}
