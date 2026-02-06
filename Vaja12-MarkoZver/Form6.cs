using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vaja12_MarkoZver
{
    /// <summary>
    /// Form6 omogoča izbiro formata za PDF pri izvozu ali shranjevanju dokumenta.
    /// Po potrditvi izbire se izbrani format shrani in obrazec se zapre.
    /// </summary>
    public partial class Form6 : Form
    {
        /// <summary>
        /// Konstruktor za inicializacijo Form6.
        /// </summary>
        public Form6()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Lastnost za shranjevanje izbranega formata PDF.
        /// </summary>
        public string izbranFormatPDF { get; set; }

        /// <summary>
        /// Dogodek za potrjevanje izbire formata.
        /// Izbran format se shrani v lastnost in obrazec se zapre.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek (v tem primeru gumb potrdi).</param>
        /// <param name="e">Podrobnosti dogodka.</param>
        private void btnPotrdi_Click(object sender, EventArgs e)
        {
            izbranFormatPDF=cmbBoxFormati.SelectedItem.ToString();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        /// <summary>
        /// Dogodek za preklic izbire. Obrazec se preprosto zapre brez potrditve.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek (v tem primeru gumb prekliči).</param>
        /// <param name="e">Podrobnosti dogodka.</param>
        private void btnPreklici_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// Dogodek za nalaganje Form6. Nastavi privzeti indeks za izbrani format.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek (v tem primeru Form6).</param>
        /// <param name="e">Podrobnosti dogodka.</param>
        private void Form6_Load(object sender, EventArgs e)
        {
            cmbBoxFormati.SelectedIndex = 4;
        }
    }
}
