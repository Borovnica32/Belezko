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
using MongoDB.Bson;
using MongoDB.Driver;
using System.Diagnostics;

namespace Vaja12_MarkoZver
{
    public partial class Form5 : Form
    {
        private Form1 referencaForm1;
        public Form5(Form1 form1)
        {
            InitializeComponent();
            referencaForm1 = form1;
        }   

        private void Form5_Load(object sender, EventArgs e)
        {
            naloziPodatke();
        }

        private void dgwZgodovina_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex==1 && e.RowIndex>=0)
            {
                string potDatoteke = dwgZgodovina.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString();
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

        private void naloziPodatke()
        {
            var client = new MongoClient("mongodb://rpi:27017");
            var db = client.GetDatabase("Belezko");
            var zgodovina = db.GetCollection<BsonDocument>("zgodovina");

            try
            {
                // Retrieve the data from the MongoDB collection
                var podatki = zgodovina.Find(new BsonDocument()).ToList();

                // Ustvarjanje DataTabele
                var podatkovnaTabela = new DataTable();
                if (podatki.Count > 0)
                {
                    foreach (var element in podatki[0].Elements)
                    {
                        if (element.Name != "_id")
                        {
                            if (element.Value.IsBsonDateTime)
                            {
                                podatkovnaTabela.Columns.Add(element.Name, typeof(DateTime));
                            }
                            else
                            {
                                podatkovnaTabela.Columns.Add(element.Name, typeof(string));
                            }
                        }
                    }
                }

                // Polnjenje DataTabel z podatki iz baze
                foreach (var dokument in podatki)
                {
                    var row = podatkovnaTabela.NewRow();
                    foreach (var element in dokument.Elements)
                    {
                        if (element.Name != "_id")
                        {
                            if (element.Value.IsBsonDateTime)
                            {
                                row[element.Name] = ((BsonDateTime)element.Value).ToLocalTime().ToString("dd/MM/yyyy HH:mm:ss");
                            }
                            else
                            {
                                row[element.Name] = element.Value.ToString();
                            }
                        }
                    }
                    podatkovnaTabela.Rows.Add(row);
                }

                dwgZgodovina.DataSource = podatkovnaTabela;
                dwgZgodovina.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Prišlo je do napake: " + ex.Message, "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
