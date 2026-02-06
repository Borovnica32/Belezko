using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Vaja12_MarkoZver
{
    /// <summary>
    /// Form2 omogoča iskanje besedila v vsebini RichTextBoxa v Form1.
    /// </summary>
    public partial class Form2 : Form
    {
        /// <summary>
        /// Referenca na instanco Form1, ki omogoča dostop do funkcij in lastnosti Form1.
        /// </summary>
        private Form1 formi;

        /// <summary>
        /// Spremlja zadnji indeks, kjer je bilo besedilo najdeno, da omogoči nadaljevanje iskanja.
        /// </summary>
        private int zadnjiIndeks = 0;

        /// <summary>
        /// Konstruktor Form2, ki sprejme instanco Form1.
        /// </summary>
        /// <param name="form1Instance">Instanca Form1, ki jo shranimo v lokalno spremenljivko.</param>
        public Form2(Form1 form1Instance)
        {
            InitializeComponent(); // Inicializacija komponent za Form2
            formi = form1Instance; // Povezava z instanco Form1
        }

        /// <summary>
        /// Dogodek, ki se sproži ob kliku na gumb za iskanje besedila v RichTextBoxu.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek (v tem primeru gumb).</param>
        /// <param name="e">Podrobnosti dogodka.</param>
        private void btnIsci_Click(object sender, EventArgs e)
        {
            // Preberemo besedilo, ki ga uporabnik išče.
            string iskanoBesedilo = txtIsci.Text;

            // Preberemo trenutno besedilo iz RichTextBoxa v Form1.
            string belezkovoBesedilo = formi.besediloBeleznice();

            // Ustvarimo RegEx vzorec za iskanje celotnih besed.
            string vzorec = $@"\b{Regex.Escape(iskanoBesedilo)}\b";

            // Poiščemo vse zadetke v besedilu.
            MatchCollection zadetki = Regex.Matches(belezkovoBesedilo, vzorec);

            // Če najdemo zadetke, nadaljujemo z obdelavo.
            if (zadetki.Count > 0)
            {
                // Pregledamo vse zadetke.
                foreach (Match match in zadetki)
                {
                    // Če je trenutni zadetek večji ali enak zadnjemu indeksu, ga obdelamo.
                    if (match.Index >= zadnjiIndeks)
                    {
                        // Povežemo z metodo iskanja v Form1 in označimo najdeno besedilo.
                        formi.iskaniVzporec(match.Index, match.Length);

                        // Posodobimo zadnji indeks, da nadaljujemo iskanje po tem zadetku.
                        zadnjiIndeks = match.Index + match.Length;

                        // Po izvedbi iskanja zaključimo funkcijo.
                        return;
                    }
                }

                // Če ni več zadetkov za iskanje, ponastavimo zadnji indeks in prikažemo sporočilo.
                MessageBox.Show("Ni več najdenih vzorcev.", "Sporočilo");
                zadnjiIndeks = 0;
            }
            else
            {
                // Če ni bilo zadetkov, prikažemo sporočilo o napaki.
                MessageBox.Show("Besedilo ni bilo najdeno.", "Sporočilo");
                zadnjiIndeks = 0; // Ponastavimo zadnji indeks
            }
        }
    }
}
