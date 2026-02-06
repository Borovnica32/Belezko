using iTextSharp.text;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;

namespace Vaja12_MarkoZver
{
    /// <summary>
    /// Form8 prikazuje seznam logov in omogoča nalaganje datotek v editor ob kliku na povezave.
    /// </summary>
    public partial class Form8 : Form
    {
        /// <summary>
        /// Reference na glavni obrazec (Form1), da se lahko povežemo z njim in naložimo datoteke v editor.
        /// </summary>
        private Form1 referencaForm1;

        /// <summary>
        /// Konstruktor Form8, ki omogoči povezavo z instanco Form1.
        /// </summary>
        /// <param name="form1">Obrazec Form1, ki se posreduje za uporabo v Form8.</param>
        public Form8(Form1 form1)
        {
            InitializeComponent();
            referencaForm1 = form1;
        }

        /// <summary>
        /// Dogodek za nalaganje logov ob nalaganju obrazca.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek (obrazec Form8).</param>
        /// <param name="e">Podrobnosti dogodka.</param>
        private void Form8_Load(object sender, EventArgs e)
        {
            naloziLoge();
            dwgZgo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        /// <summary>
        /// Metoda za nalaganje logov iz vira podatkov.
        /// Pridobi seznam logov in jih prikaže v DataGridView kontrolniku.
        /// </summary>
        private void naloziLoge()
        {
            try
            {
                // Pridobivanje seznama z logi
                List<logDokument.LogEntryZgo> logs = logDokument.beriLogeZgo();

                // Dodamo loge v dgwLog
                dwgZgo.DataSource = logs;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Napaka nalaganja logov" + ex, "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Dogodek za obdelavo klikov na celice v DataGridView.
        /// Če je bila kliknjena celica v drugi stolpec (s povezavo do datoteke), poskuša naložiti datoteko v editor.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek (DataGridView).</param>
        /// <param name="e">Podrobnosti dogodka (vključno s številko vrstice in stolpca).</param>
        private void dwgZgo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 1 && e.RowIndex >= 0)
            {
                string potDatoteke = dwgZgo.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString();
                if (File.Exists(potDatoteke))
                {
                    Form1 form1 = Application.OpenForms.OfType<Form1>().FirstOrDefault();

                    if (form1 == null)
                    {
                        form1 = new Form1();
                        form1.Show();
                    }
                    form1.naloziDatotekoVEditor(potDatoteke);
                    logDokument.pisiLog("Nalaganje podatkov datoteke " + potDatoteke + " v editor", EventLogEntryType.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Datoteka ne obstaja:\n" + potDatoteke, "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    logDokument.pisiLog("Datoteka ne obstaja: " + potDatoteke, EventLogEntryType.Error);
                }
            }
        }
    }
}
