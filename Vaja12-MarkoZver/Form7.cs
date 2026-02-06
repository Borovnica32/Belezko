using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vaja12_MarkoZver
{
    /// <summary>
    /// Form7 omogoča prikaz logov v obliki DataGridView. 
    /// Ob nalaganju aplikacije se logi naložijo iz vira (najverjetneje datoteke) in prikažejo v tabeli.
    /// </summary>
    public partial class Form7 : Form
    {
        /// <summary>
        /// Konstruktor za inicializacijo Form7.
        /// </summary>
        public Form7()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Dogodek za nalaganje logov ob nalaganju Form7.
        /// Nastavi način prilagajanja širine stolpcev in naloži loge.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek (v tem primeru Form7).</param>
        /// <param name="e">Podrobnosti dogodka.</param>
        private void Form7_Load(object sender, EventArgs e)
        {
            naloziLoge();
            dgwLog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        /// <summary>
        /// Naloži loge iz vira in jih prikaže v DataGridView.
        /// </summary>
        private void naloziLoge()
        {
            try
            {
                // Pridobivanje seznama z logi
                List<logDokument.LogEntry> logs = logDokument.beriLoge();

                // Dodamo loge v dgwLog
                dgwLog.DataSource = logs;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Napaka nalaganja logov" + ex, "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
