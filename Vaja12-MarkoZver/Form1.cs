using System;                           // Omogoča dostop do osnovnih funkcionalnosti .NET, kot so podatkovni tipi in operacije na objektih.
using System.Collections.Generic;       // Omogoča uporabo generičnih zbirk, kot so List<T> in Dictionary<TKey, TValue>.
using System.Drawing;                   // Omogoča delo z grafiko, slikami, barvami in oblikovanjem besedila v aplikaciji.
using System.Drawing.Printing;          // Omogoča tiskanje vsebine, vključuje podporo za tiskanje in nastavitve tiskanja (npr. PrintDocument).
using System.IO;                        // Omogoča delo z datotekami in mapami (npr. nalaganje, branje, shranjevanje in manipulacija z datotekami).
using System.Linq;                      // Omogoča uporabo LINQ (Language Integrated Query) za enostavno poizvedovanje po zbirkah in filtriranje podatkov.
using System.Windows.Forms;             // Omogoča ustvarjanje aplikacij z Windows Forms, vključno z uporabo form, gumbov, besedilnih polj, itd.
using YourNamespace;                    // Omogoča dostop do razredov in funkcionalnosti, ki so definirane v vašem lastnem prostoru imen.
using iTextSharp.text;                  // Omogoča uporabo knjižnice iTextSharp za obdelavo in ustvarjanje PDF dokumentov.
using iTextSharp.text.pdf;              // Omogoča uporabo PDF specifičnih funkcij knjižnice iTextSharp, kot je ustvarjanje PDF dokumentov z PdfWriter.
using System.Text.RegularExpressions;   // Omogoča delo z regularnimi izrazi za iskanje, preverjanje in manipulacijo besedila.
using System.Diagnostics;               // Omogoča uporabo funkcionalnosti za diagnosticiranje, kot je beleženje dogodkov v dnevnik ali spremljanje procesov.
using System.Text;
using iTextSharp.tool.xml;



namespace Vaja12_MarkoZver
{
    // Glavni obrazec, ki predstavlja uporabniški vmesnik (Form1)
    public partial class Form1 : Form
    {
        // Spremenljivka za tiskanje
        private PrintDocument pd;

        // Boolean spremenljivke za spremljanje različnih stanj v aplikaciji
        public bool preverjanjestatusavrstice = true;
        public bool preverjanjeShranjevanja = false;
        public bool orodnaVrstivca = false;
        public bool statusnaVrstica = false;

        // Shranjevanje imena trenutno odprte datoteke
        public string trenutnoImeDat = null;

        // Števec za sledenje številu odprtih zavihkov (Tab pages)
        private int tabStevec = 1;

        // Boolean spremenljivka za spremljanje stanja statusne vrstice
        public bool statusStatVrstice = true;

        // Število znakov in besed v dokumentu
        public int steviloZnakov, steviloBesed;

        // Seznam podobnih datotek, verjetno za pomoč pri iskanju ali odprtju podobnih datotek
        public List<string> podobneDatoteke = new List<string>();

        // Končna velikost dokumenta (morda za tiskanje ali izvoz v PDF)
        public string koncnaVelikost = "";

        /// <summary>
        /// Konstruktor obrazca `Form1`.
        /// - Inicializira komponente obrazca s klicem `InitializeComponent`.
        /// - Ustvari nov objekt `PrintDocument` za tiskanje.
        /// - Pripne dogodek `PrintPage` na metodo `NatisniStran`, ki obdeluje tiskanje posameznih strani.
        /// - Kliče metodo `inisializacijaCasa` za nastavitev časovnega mehanizma.
        /// </summary>
        public Form1()
        {
            InitializeComponent();
            pd = new PrintDocument();
            pd.PrintPage += new PrintPageEventHandler(NatisniStran);
            inisializacijaCasa();
        }

        /// <summary>
        /// Ob nalaganju obrazca Form1 (Form1_Load) se izvede inicializacija naslednjih elementov:
        /// - Element z imenom `stZnakov` se nastavi na "Število znakov: 0".
        /// - Element z imenom `stBesed` se nastavi na "Število besed: " + steviloBesed.ToString().
        /// - V dnevnik programa (log) se vnese zapis o zagonu programa.
        /// - Element z imenom `datum` se nastavi na trenutni datum in čas v formatu "dd. MM. yyyy HH:mm:ss".
        /// </summary>
        /// <param name="sender">Objekt, ki sproži dogodek (ni uporabljen v tej metodi).</param>
        /// <param name="e">Podatki o dogodku (ni uporabljen v tej metodi).</param>
        private void Form1_Load(object sender, EventArgs e)
        {
            this.stZnakov.Text = "Število znakov: 0";
            this.stBesed.Text = "Število besed: " + steviloBesed.ToString();
            logDokument.pisiLog("Zagon programa", EventLogEntryType.Information);
            this.datum.Text = DateTime.Now.ToString("dd. MM. yyyy HH:mm:ss");
        }

        /// <summary>
        /// Inicializira časovni mehanizem (timer), ki se uporablja za posodobitve časa in datuma.
        /// - Ustvari nov objekt `Timer`.
        /// - Pripne dogodek `Tick` na metodo `timerDatCas_Tick`.
        /// - Zažene časovnik z metodo `Start`.
        /// </summary>
        private void inisializacijaCasa()
        {
            // Iniscializacija timerja
            timerDatCas = new Timer();
            timerDatCas.Tick += timerDatCas_Tick;
            timerDatCas.Start(); // Začetek timerja
        }

        /// <summary>
        /// Posodobi prikaz trenutnega datuma in časa na elementu `datum`.
        /// - Dogodek `Tick` časovnika klice to metodo.
        /// - Datum in čas sta prikazana v formatu "dd. MM. yyyy HH:mm:ss".
        /// </summary>
        /// <param name="sender">Objekt, ki sproži dogodek (časovnik).</param>
        /// <param name="e">Podatki o dogodku.</param>
        private void timerDatCas_Tick(object sender, EventArgs e)
        {
            this.datum.Text = DateTime.Now.ToString("dd. MM. yyyy HH:mm:ss");
        }

        /// <summary>
        /// Ob spremembi vsebine v elementu `rchTxtBox` posodobi število znakov, besed in kliče metodo za štetje vrstic in stolpcev.
        /// - Posodobi oznako `stZnakov` z dolžino besedila.
        /// - Kliče metodo `StejVrsticeinStolpce` za dodatne posodobitve.
        /// - Posodobi spremenljivki `steviloZnakov` in `steviloBesed`.
        /// - Posodobi oznako `stBesed` s številom besed.
        /// </summary>
        /// <param name="sender">Objekt, ki sproži dogodek (besedilno polje).</param>
        /// <param name="e">Podatki o dogodku.</param>
        private void rchTxtBox_TextChanged(object sender, EventArgs e)
        {
            this.stZnakov.Text = "Število znakov: " + this.rchTxtBox.TextLength;
            StejVrsticeinStolpce();
            steviloZnakov = this.rchTxtBox.TextLength;
            steviloBesed = StejBesede(rchTxtBox);
            this.stBesed.Text = "Število besed: " + steviloBesed.ToString();
        }

        /// <summary>
        /// Prešteje število besed v vsebini elementa `RichTextBox`.
        /// - Besede so ločene z nebesednimi znaki (definirano z regularnim izrazom).
        /// - Ignorira prazne ali bele znake.
        /// </summary>
        /// <param name="richTextBox">Element `RichTextBox`, katerega vsebina se analizira.</param>
        /// <returns>Število besed v vsebini.</returns>
        private int StejBesede(RichTextBox richTextBox)
        {
            string content = richTextBox.Text;
            string[] words = Regex.Split(content, @"\W+");
            return words.Count(word => !string.IsNullOrWhiteSpace(word));
        }

        /// <summary>
        /// Ob kliku na element za spremembo barve ozadja:
        /// - Kliče metodo `SpremeniBarvoOzadja`, ki spremeni barvo ozadja.
        /// - Zapiše dogodek o spremembi barve ozadja v dnevnik programa.
        /// </summary>
        /// <param name="sender">Objekt, ki sproži dogodek (gumb ali meni).</param>
        /// <param name="e">Podatki o dogodku.</param>
        private void BarvaOzadja_Click(object sender, EventArgs e)
        {
            SpremeniBarvoOzadja();
            logDokument.pisiLog("Sprememba barva ozadja", EventLogEntryType.Information);
        }

        /// <summary>
        /// Ob kliku na element za spremembo barve besedila:
        /// - Kliče metodo `SpremeniBarvoTexta`, ki spremeni barvo besedila.
        /// - Zapiše dogodek o spremembi barve besedila v dnevnik programa.
        /// </summary>
        /// <param name="sender">Objekt, ki sproži dogodek (gumb ali meni).</param>
        /// <param name="e">Podatki o dogodku.</param>
        private void BarvaPisave_Click(object sender, EventArgs e)
        {
            SpremeniBarvoTexta();
            logDokument.pisiLog("Sprememba barve besedila", EventLogEntryType.Information);
        }

        /// <summary>
        /// Dogodkovna metoda za shranjevanje datoteke.
        /// - Ob klicu sproži metodo `shrani`, ki shrani trenutno vsebino besedilnega polja.
        /// </summary>
        /// <param name="sender">Objekt, ki sproži dogodek (npr. gumb ali meni).</param>
        /// <param name="e">Podatki o dogodku.</param>
        private void shraniDatoteko(object sender, EventArgs e)
        {
            shrani();
        }

        /// <summary>
        /// Shrani vsebino besedilnega polja `rchTxtBox` v datoteko.
        /// - Če je ime trenutne datoteke (`trenutnoImeDat`) že določeno, datoteko shrani neposredno.
        /// - Če ime trenutne datoteke ni določeno, prikaže pogovorno okno za izbiro datoteke in nato shrani.
        /// - Zapiše informacije o datoteki v log programa, vključno z velikostjo datoteke, potjo in številom znakov ter besed.
        /// - Prikaže morebitne napake, če pride do težav pri shranjevanju.
        /// </summary>
        private void shrani()
        {
            if (trenutnoImeDat != null)
            {
                rchTxtBox.SaveFile(trenutnoImeDat, RichTextBoxStreamType.RichText);
            }
            else
            {
                SaveFileDialog saveFile1 = new SaveFileDialog
                {
                    DefaultExt = "*.rtf",
                    Filter = "RTF Files|*.rtf"
                };

                if (saveFile1.ShowDialog() == DialogResult.OK && !string.IsNullOrEmpty(saveFile1.FileName))
                {
                    rchTxtBox.SaveFile(saveFile1.FileName, RichTextBoxStreamType.RichText);
                    trenutnoImeDat = saveFile1.FileName;

                }
            }
            logDokument.pisiLog("Shranjevanje datoteke: " + trenutnoImeDat, EventLogEntryType.Information);
            string fileName = Path.GetFileName(trenutnoImeDat);
            string pathToFile="";
            string fileType = "";
            try
            {
                if (!string.IsNullOrEmpty(trenutnoImeDat))
                {
                    pathToFile = Path.GetFullPath(trenutnoImeDat);
                    fileType = Path.GetExtension(trenutnoImeDat);
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Napaka shranjevanja", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            long velikostDat = 0;
            try
            {
                // Preverimo če datoteka obstaja predem pridobimo njeno velikost
                var informacijeDat = new FileInfo(pathToFile);
                if (informacijeDat.Exists)
                {
                    velikostDat = informacijeDat.Length; // Velikost datoteke v bitih
                    koncnaVelikost = velikost(velikostDat);
                }
                else
                {
                    // Se zgodi če datoteka ne obstaja
                    MessageBox.Show("Datoteka ni bila najdena.", "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            catch (ArgumentException)
            {
                //Se ne zgodi nič tako je želeno!
            }
            catch (Exception ex)
            {
                MessageBox.Show("Napaka: " + ex.Message, "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            logDokument.pisiLogZgo(fileName, pathToFile, fileType, koncnaVelikost, steviloZnakov, steviloBesed, DateTime.Now);
        }

        /// <summary>
        /// Poravna trenutno izbrano besedilo v `rchTxtBox` na levo.
        /// </summary>
        private void LevaPoravnavaTexta()
        {
            this.rchTxtBox.SelectionAlignment = HorizontalAlignment.Left;
        }

        /// <summary>
        /// Poravna trenutno izbrano besedilo v `rchTxtBox` na desno.
        /// </summary>
        private void DesnaPoravnavaTexta()
        {
            this.rchTxtBox.SelectionAlignment = HorizontalAlignment.Right;
        }

        /// <summary>
        /// Poravna trenutno izbrano besedilo v `rchTxtBox` na sredino.
        /// </summary>
        private void SrednjaPoravnavaTexta()
        {
            this.rchTxtBox.SelectionAlignment = HorizontalAlignment.Center;
        }

        /// <summary>
        /// Ob kliku na meni "Leva poravnava" pokliče metodo za levo poravnavo besedila.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek.</param>
        /// <param name="e">Podatki o dogodku.</param>
        private void levaPoravnavaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LevaPoravnavaTexta();
        }

        /// <summary>
        /// Ob kliku na meni "Srednja poravnava" pokliče metodo za srednjo poravnavo besedila.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek.</param>
        /// <param name="e">Podatki o dogodku.</param>
        private void srednjaPoravnavaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SrednjaPoravnavaTexta();
        }

        /// <summary>
        /// Ob kliku na meni "Desna poravnava" pokliče metodo za desno poravnavo besedila.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek.</param>
        /// <param name="e">Podatki o dogodku.</param>
        private void desnaPoravnavaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DesnaPoravnavaTexta();
        }

        /// <summary>
        /// Odpre pogovorno okno za izbiro barve in nastavi izbrano barvo kot ozadje `rchTxtBox`.
        /// </summary>
        private void SpremeniBarvoOzadja()
        {
            if (this.barvniDialog.ShowDialog() == DialogResult.OK)
            {
                this.rchTxtBox.BackColor = this.barvniDialog.Color;
            }
        }

        /// <summary>
        /// Odpre pogovorno okno za izbiro barve in nastavi izbrano barvo kot barvo besedila v `rchTxtBox`.
        /// </summary>
        private void SpremeniBarvoTexta()
        {
            if (this.barvniDialog.ShowDialog() == DialogResult.OK)
            {
                this.rchTxtBox.SelectionColor = this.barvniDialog.Color;
            }
        }

        /// <summary>
        /// Odpre pogovorno okno za izbiro pisave in nastavi izbrano pisavo za trenutno izbrano besedilo v `rchTxtBox`.
        /// </summary>
        private void SpremeniVrstoPisave()
        {
            if (this.pisavaDialog.ShowDialog() == DialogResult.OK)
            {
                this.rchTxtBox.SelectionFont = this.pisavaDialog.Font;
            }
        }

        /// <summary>
        /// Ob kliku na meni "Pisava" pokliče metodo za spremembo vrste pisave.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek.</param>
        /// <param name="e">Podatki o dogodku.</param>
        private void pisavaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SpremeniVrstoPisave();
        }

        /// <summary>
        /// Ob kliku na meni "Barva pisave" pokliče metodo za spremembo barve besedila.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek.</param>
        /// <param name="e">Podatki o dogodku.</param>
        private void barvaPisaveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SpremeniBarvoTexta();
        }

        /// <summary>
        /// Ob kliku na meni "Barva ozadja" pokliče metodo za spremembo barve ozadja.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek.</param>
        /// <param name="e">Podatki o dogodku.</param>
        private void barvaOzadjaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SpremeniBarvoOzadja();
        }

        /// <summary>
        /// Ustvari novo beležko z uporabo metode `NovaBelezka2`.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek.</param>
        /// <param name="e">Podatki o dogodku.</param>
        private void NovaBelezka_Click(object sender, EventArgs e)
        {
            NovaBelezka2();
        }

        /// <summary>
        /// Odpre datoteko v urejevalniku, jo prikaže v `RichTextBox` in ustvari nov zavihek z imenom datoteke.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek.</param>
        /// <param name="e">Podatki o dogodku.</param>
        private void odpriDatoteko(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "RTF Files|*.rtf";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    rchTxtBox.Clear();
                    rchTxtBox.LoadFile(openFileDialog.FileName, RichTextBoxStreamType.RichText);

                    string trenutnoImeDat = openFileDialog.FileName;
                    TabPage newTabPage = new TabPage(Path.GetFileName(trenutnoImeDat));
                    tabControl1.TabPages.Add(newTabPage);
                    newTabPage.Tag = trenutnoImeDat;
                    tabControl1.SelectedTab = newTabPage;
                    logDokument.pisiLog("Odpiranje datoteke: " + trenutnoImeDat, EventLogEntryType.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Zgodila se je napaka: " + ex.Message, "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    logDokument.pisiLog("Napaka pri odpiranju datoteke: " + ex.Message, EventLogEntryType.Error);

                }
            }
            
        }

        /// <summary>
        /// Pretvori velikost datoteke iz bajtov v berljivo obliko (B, KB, MB).
        /// </summary>
        /// <param name="velikostDatBytes">Velikost datoteke v bajtih.</param>
        /// <returns>Niz, ki predstavlja velikost datoteke v ustrezni enoti.</returns>
        private string velikost(double velikostDatBytes)
        {
            // Mega bytes
            if (velikostDatBytes >= 1024 * 1024)
            {
                velikostDatBytes = Math.Round(velikostDatBytes / (1024 * 1024), 2);
                return velikostDatBytes.ToString() + " MB";
            }
            else
            {
                // Kilo bytes
                if (velikostDatBytes >= 1024)
                {
                    velikostDatBytes = Math.Round(velikostDatBytes / 1024, 2) ;
                    return velikostDatBytes.ToString() + " KB";
                }
                else
                {
                    // Bytes
                    velikostDatBytes = Math.Round(velikostDatBytes, 2);
                    return velikostDatBytes.ToString() + " B";
                }
            }
        }

        /// <summary>
        /// Naloži datoteko iz določene poti v urejevalnik in ustvari nov zavihek.
        /// </summary>
        /// <param name="potDatoteke">Popolna pot do datoteke.</param>
        public void naloziDatotekoVEditor(string potDatoteke)
        {
            try
            {
                if (File.Exists(potDatoteke))
                {
                    rchTxtBox.Clear();
                    rchTxtBox.LoadFile(potDatoteke, RichTextBoxStreamType.RichText);

                    trenutnoImeDat = potDatoteke;

                    // Vstvarimo nov tab za novo datoteko
                    TabPage noviTab = new TabPage(Path.GetFileName(trenutnoImeDat));
                    tabControl1.TabPages.Add(noviTab);
                    noviTab.Tag = trenutnoImeDat;
                    tabControl1.SelectedTab = noviTab;

                    this.BringToFront();
                }
                else
                {
                    MessageBox.Show("Datoteka ne obstaja.", "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Zgodila se je napaka: " + ex.Message, "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Kopira trenutno izbrano besedilo v odložišče.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek.</param>
        /// <param name="e">Podatki o dogodku.</param>
        private void kopiraj(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(rchTxtBox.SelectedText))
            {
                Clipboard.SetText(rchTxtBox.SelectedText);
            }
        }

        /// <summary>
        /// Prilepi besedilo iz odložišča na trenutno mesto v `RichTextBox`.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek.</param>
        /// <param name="e">Podatki o dogodku.</param>
        private void prilepi(object sender, EventArgs e)
        {
            if (Clipboard.ContainsText())
            {
                string clipboardText = Clipboard.GetText();
                this.rchTxtBox.SelectedText = clipboardText;
            }
        }

        /// <summary>
        /// Izreže trenutno izbrano besedilo v `RichTextBox`.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek.</param>
        /// <param name="e">Podatki o dogodku.</param>
        private void izrezi(object sender, EventArgs e)
        {
            this.rchTxtBox.SelectedText = "";
        }

        /// <summary>
        /// Odpre pogovorno okno za nastavitev strani za tiskanje.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek.</param>
        /// <param name="e">Podatki o dogodku.</param>
        private void btnPageSetup_Click(object sender, EventArgs e)
        {
            PageSetupDialog pageSetupDialog = new PageSetupDialog();
            pageSetupDialog.PageSettings = pd.DefaultPageSettings;
            pageSetupDialog.PrinterSettings = pd.PrinterSettings;

            if (pageSetupDialog.ShowDialog() == DialogResult.OK)
            {
                pd.DefaultPageSettings = pageSetupDialog.PageSettings;
                pd.PrinterSettings = pageSetupDialog.PrinterSettings;
            }
        }

        /// <summary>
        /// Prikaže predogled trenutnega dokumenta za tiskanje.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek.</param>
        /// <param name="e">Podatki o dogodku.</param>
        private void btnPreview_Click(object sender, EventArgs e)
        {
            PrintPreviewDialog previewDialog = new PrintPreviewDialog();
            previewDialog.Document = pd;
            previewDialog.ShowDialog();
        }

        /// <summary>
        /// Odpre pogovorno okno za tiskanje dokumenta in pošlje dokument na tiskalnik.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek.</param>
        /// <param name="e">Podatki o dogodku.</param>
        private void btnNatisni_Click(object sender, EventArgs e)
        {
            PrintDocument pd = new PrintDocument();
            pd.PrintPage += pd_PrintPage;

            PrintDialog printDialog = new PrintDialog();
            printDialog.Document = pd;

            if (printDialog.ShowDialog() == DialogResult.OK)
            {
                pd.Print();
                logDokument.pisiLog("Tiskanje dokumenta", EventLogEntryType.Information);
            }
        }

        private void pd_PrintPage(object sender, PrintPageEventArgs e)
        {
            RichTextBoxPrinter.PrintRichTextBox(e, rchTxtBox);
        }


        /// <summary>
        /// Natisne trenutno stran v `RichTextBox` v izbranem formatu, barvi in poravnavi.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek.</param>
        /// <param name="e">Podatki o dogodku tiskanja.</param>
        private void NatisniStran(object sender, PrintPageEventArgs e)
        {
            string textToPrint = rchTxtBox.Text;
            System.Drawing.Font printFont = rchTxtBox.SelectionFont ?? rchTxtBox.Font;
            Color printColor = rchTxtBox.SelectionColor;
            HorizontalAlignment printAlignment = rchTxtBox.SelectionAlignment;

            StringFormat format = new StringFormat();
            switch (printAlignment)
            {
                case HorizontalAlignment.Left:
                    format.Alignment = StringAlignment.Near;
                    break;
                case HorizontalAlignment.Center:
                    format.Alignment = StringAlignment.Center;
                    break;
                case HorizontalAlignment.Right:
                    format.Alignment = StringAlignment.Far;
                    break;
            }

            RectangleF rect = new RectangleF(e.MarginBounds.Left, e.MarginBounds.Top, e.MarginBounds.Width, e.MarginBounds.Height);
            e.Graphics.DrawString(textToPrint, printFont, new SolidBrush(printColor), rect, format);
        }

        /// <summary>
        /// Izvede ukaz za "undo" (razveljavitev prejšnje akcije) v `RichTextBox`-u.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek.</param>
        /// <param name="e">Podatki o dogodku.</param>
        private void Nazaj_Click(object sender, EventArgs e)
        {
            rchTxtBox.Undo();
        }

        /// <summary>
        /// Izvede ukaz za "redo" (ponovno izvedbo razveljavljene akcije) v `RichTextBox`-u.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek.</param>
        /// <param name="e">Podatki o dogodku.</param>
        private void Naprej_Click(object sender, EventArgs e)
        {
            rchTxtBox.Redo();
        }

        /// <summary>
        /// Ob kliku z miško na `RichTextBox`-u, izračuna in prikaže trenutne številke vrstice in stolpca.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek.</param>
        /// <param name="e">Podatki o dogodku.</param>
        private void rchTxtBox_MouseClick(object sender, MouseEventArgs e)
        {
            StejVrsticeinStolpce();
        }

        /// <summary>
        /// Izračuna številko vrstice in stolpca trenutne izbire v `RichTextBox`-u.
        /// </summary>
        private void StejVrsticeinStolpce()
        {
            int vrstica = rchTxtBox.GetLineFromCharIndex(rchTxtBox.SelectionStart) + 1;
            int stolpec = rchTxtBox.SelectionStart - rchTxtBox.GetFirstCharIndexFromLine(vrstica - 1) + 1;

            Ln.Text = "Ln: " + vrstica.ToString();
            Col.Text = "Col: " + stolpec.ToString();
        }

        /// <summary>
        /// Ustvari nov dokument v novem zavihku v aplikaciji.
        /// </summary>
        private void NovaBelezka2()
        {
            TabPage noviTab = new TabPage();
            noviTab.Text = "Dokument " + (tabStevec + 1);

            RichTextBox newRichTextBox = new RichTextBox();
            newRichTextBox.Dock = DockStyle.Fill;

            tabControl1.TabPages.Add(noviTab);

            noviTab.Controls.Add(newRichTextBox);

            newRichTextBox.Clear();

            tabStevec++;
        }

        /// <summary>
        /// Ob spremembi izbranega zavihka, naloži vsebino ustrezne datoteke v `RichTextBox`.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek.</param>
        /// <param name="e">Podatki o dogodku.</param>
        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedTab != null && tabControl1.SelectedTab.Tag != null)
            {
                string datIme = tabControl1.SelectedTab.Tag.ToString();

                rchTxtBox.LoadFile(datIme, RichTextBoxStreamType.RichText);
                
                trenutnoImeDat = datIme;
            }
        }

        /// <summary>
        /// Zapre trenutni zavihek po potrditvi ali zavrnitvi shranjevanja sprememb.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek.</param>
        /// <param name="e">Podatki o dogodku.</param>
        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (tabControl1.TabPages.Count > 0)
            {
                int izbraviIndeks = tabControl1.SelectedIndex;

                tabControl1.TabPages.RemoveAt(izbraviIndeks);

                if (trenutnoImeDat == null || this.rchTxtBox.Modified)
                {
                    DialogResult result = MessageBox.Show("Ali želite shraniti vsebino tega dokumenta?", "Obvestilo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (result == DialogResult.Yes)
                    {
                        shrani();
                    }
                }
            }
            else
            {
                MessageBox.Show("Ni zavihkov za zapiranje.", "Obvestilo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        /// <summary>
        /// Pridobi besedilo iz trenutne beležke (RichTextBox).
        /// </summary>
        /// <returns>Besedilo trenutne beležke.</returns>
        public string besediloBeleznice()
        {
            string besediloBeleznice = rchTxtBox.Text;
            return besediloBeleznice;
        }

        /// <summary>
        /// Izvede iskanje besedila preko odpre oblike za iskanje.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek.</param>
        /// <param name="e">Podatki o dogodku.</param>
        private void isci_Click(object sender, EventArgs e)
        {
            var formaIsci = new Form2(this);
            formaIsci.Show();
        }

        /// <summary>
        /// Označi tekst znotraj `RichTextBox`-a na osnovi določenih začetnih in končnih indeksov.
        /// </summary>
        /// <param name="startIndex">Začetni indeks v besedilu.</param>
        /// <param name="length">Dolžina označenega besedila.</param>
        public void iskaniVzporec(int startIndex, int length)
        {
            rchTxtBox.Select(startIndex, length);
            rchTxtBox.Focus();
        }

        /// <summary>
        /// Zapre aplikacijo po potrditvi zaprtja preko menija.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek.</param>
        /// <param name="e">Podatki o dogodku.</param>
        private void izhodToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// Ustvari novo okno z novo beležko.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek.</param>
        /// <param name="e">Podatki o dogodku.</param>
        private void novoOkno_Click(object sender, EventArgs e)
        {
            var NovaBelezka = new Form1();
            Program.RegisterNewForm(NovaBelezka);
            NovaBelezka.Show();
            logDokument.pisiLog("Odpiranje nove beležke", EventLogEntryType.Information);
        }

        /// <summary>
        /// Poveča velikost pisave v `RichTextBox`-u.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek.</param>
        /// <param name="e">Podatki o dogodku.</param>
        private void povecajToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rchTxtBox.Font= new System.Drawing.Font(rchTxtBox.Font.FontFamily, rchTxtBox.Font.Size+2);
        }

        /// <summary>
        /// Zmanjša velikost pisave v `RichTextBox`-u.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek.</param>
        /// <param name="e">Podatki o dogodku.</param>
        private void pomanjšajToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rchTxtBox.Font = new System.Drawing.Font(rchTxtBox.Font.FontFamily, rchTxtBox.Font.Size - 2);
        }

        /// <summary>
        /// Omogoči ali onemogoči prikaz statusne vrstice.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek.</param>
        /// <param name="e">Podatki o dogodku.</param>
        private void statVrstica_Click(object sender, EventArgs e)
        {
            if (statusStatVrstice==true)
            {
                StatusnaVrstica.Visible = false;
                statusStatVrstice = false;
            }
            else
            {
                StatusnaVrstica.Visible = true;
                statusStatVrstice = true;
            }
        }

        /// <summary>
        /// Vstavi trenutni čas in datum v `RichTextBox` na trenutno izbrano pozicijo.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek.</param>
        /// <param name="e">Podatki o dogodku.</param>
        private void časDatumToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string CasDatum = DateTime.Now.ToString("HH:mm dd. MM. yyyy");
            int pozicija = rchTxtBox.SelectionStart;
            this.rchTxtBox.Text= this.rchTxtBox.Text.Insert(pozicija, CasDatum);
            this.rchTxtBox.SelectionStart = pozicija + CasDatum.Length;
            this.rchTxtBox.SelectionLength = 0;
        }

        /// <summary>
        /// Pokaže obliko za iskanje, ki je vezana na drugo funkcionalnost.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek.</param>
        /// <param name="e">Podatki o dogodku.</param>
        private void toolStripMenuItem1_Click_1(object sender, EventArgs e)
        {
            var formaIsci = new Form3(this);
            formaIsci.Show();
        }

        /// <summary>
        /// Posodobi besedilo beležke z novim besedilom.
        /// </summary>
        /// <param name="novoBesedilo">Novo besedilo za beležko.</param>
        public void posodobiBesediloBeleznice(string novoBesedilo)
        {
            rchTxtBox.Text = novoBesedilo;
        }

        /// <summary>
        /// Pokaže funkcionalnost za primerjavo dveh dokumentov.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek.</param>
        /// <param name="e">Podatki o dogodku.</param>
        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            var formaPrimerjaj = new Form4();
            formaPrimerjaj.Show();
        }

        /// <summary>
        /// Izvozi trenutno besedilo v `RichTextBox` v PDF format, glede na izbrano velikost strani.
        /// </summary>
        /// <param name="pageSize">Velikost strani za PDF dokument.</param>
        private void izvoziPDF(string pageSize)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "PDF Files|*.pdf";
            saveFileDialog.Title = "Shrani kot PDF";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                Document pdfDoc = new Document(DobiVelikostStrani(pageSize), 50f, 50f, 50f, 50f);
                try
                {
                    PdfWriter writer = PdfWriter.GetInstance(pdfDoc, new FileStream(saveFileDialog.FileName, FileMode.Create));
                    pdfDoc.Open();

                    string html = RtfToHtmlConverter.ConvertRtfToHtml(rchTxtBox.Rtf);
                    using (StringReader sr = new StringReader(html))
                    {
                        XMLWorkerHelper.GetInstance().ParseXHtml(writer, pdfDoc, sr);
                    }

                    pdfDoc.Close();
                    MessageBox.Show("Izvoz je bil uspešen!", "Uspešen izvoz", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Napaka pri izvozu dokumenta: " + ex.Message, "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    if (pdfDoc.IsOpen()) pdfDoc.Close();
                }
            }
        }



        /// <summary>
        /// Ob meniju za izvozi PDF datoteko, se odpre okno za izbiro formatiranja strani in izvozi dokument.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek.</param>
        /// <param name="e">Podatki o dogodku.</param>
        private void izvoziPDFToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (rchTxtBox.Text != "")
            {
                Form6 form6 = new Form6();
                if (form6.ShowDialog() == DialogResult.OK)
                {
                    //Dobimo izbrano velikost strani
                    string izbranFormatPDF = form6.izbranFormatPDF;

                    //Klic funkcije za izvoz besedila v PDF
                    izvoziPDF(izbranFormatPDF);
                }
            }
            else
            {
                MessageBox.Show("Ni vsebine za izvoz v PDF.", "Napaka izvoza", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }            
        }

        /// <summary>
        /// Označi izbrano besedilo z barvo ozadja.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek.</param>
        /// <param name="e">Podatki o dogodku.</param>
        private void označiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
             if (rchTxtBox.SelectionLength > 0 && this.barvniDialog.ShowDialog() == DialogResult.OK)
             {
                rchTxtBox.SelectionBackColor = this.barvniDialog.Color;
             }
        }

        /// <summary>
        /// Nastavi barvo ozadja izbranega besedila ob določenih ključih.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek.</param>
        /// <param name="e">Podatki o dogodku.</param>
        private void rchTxtBox_KeyDown(object sender, KeyEventArgs e)
        {
            if((e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter || e.KeyCode == Keys.Escape) && rchTxtBox.SelectionBackColor != SystemColors.ControlDark)
            {
                rchTxtBox.SelectionBackColor = SystemColors.ControlDark;
            }
        }

        /// <summary>
        /// Pokaže log dogodkov v aplikaciji.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek.</param>
        /// <param name="e">Podatki o dogodku.</param>
        private void logToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form7 = new Form7();
            form7.Show();
        }

        /// <summary>
        /// Ob zapiranju aplikacije izbriše vse dogodke v dnevniku.
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek.</param>
        /// <param name="e">Podatki o dogodku.</param>
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (EventLog.SourceExists("logDogodkov"))
                {
                    EventLog.Delete("logDogodkov");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Napaka brisanja logov" + ex.Message, "Napaka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Pokaže funkcionalnost za ustvarjanje zgoščenke (ISO9660 format).
        /// </summary>
        /// <param name="sender">Objekt, ki je sprožil dogodek.</param>
        /// <param name="e">Podatki o dogodku.</param>
        private void zgoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form8 = new Form8(this);
            form8.Show();
        }

        private void vstaviSlikoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Title = "Izberite slike",
                Filter = "Image Files|*.bmp;*.jpg;*.jpeg;*.png;*.gif",
                Multiselect = true
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                foreach (string fileName in openFileDialog.FileNames) // Vstavimo vsalo sliko z zanko foreach
                {
                    System.Drawing.Image img = System.Drawing.Image.FromFile(fileName);
                    VstaviSlikovRTCHtxtBox(img);
                }
            }
        }

        private void VstaviSlikovRTCHtxtBox(System.Drawing.Image img)
        {
            if (img == null) return;

            // Kopiramo sliko v clipboard
            Clipboard.SetImage(img);

            // Prilepimo sliko v RichTextBox
            rchTxtBox.Paste();
        }

        /// <summary>
        /// Dobi velikost strani za PDF dokument na osnovi izbranega formata strani.
        /// </summary>
        /// <param name="velikostStraniPDF">Izbrana velikost strani v PDF.</param>
        /// <returns>Velikost strani kot objekt `iTextSharp.text.Rectangle`.</returns>
        private iTextSharp.text.Rectangle DobiVelikostStrani(string velikostStraniPDF)
        {
            var velikostiStrani = new Dictionary<string, iTextSharp.text.Rectangle>
            {
                { "A0", iTextSharp.text.PageSize.A0 },
                { "A1", iTextSharp.text.PageSize.A1 },
                { "A2", iTextSharp.text.PageSize.A2 },
                { "A3", iTextSharp.text.PageSize.A3 },
                { "A4", iTextSharp.text.PageSize.A4 },
                { "A5", iTextSharp.text.PageSize.A5 },
                { "A6", iTextSharp.text.PageSize.A6 },
                { "A7", iTextSharp.text.PageSize.A7 },
                { "A8", iTextSharp.text.PageSize.A8 },
                { "A9", iTextSharp.text.PageSize.A9 },
                { "B0", iTextSharp.text.PageSize.B0 },
                { "B1", iTextSharp.text.PageSize.B1 },
                { "B2", iTextSharp.text.PageSize.B2 },
                { "B3", iTextSharp.text.PageSize.B3 },
                { "B4", iTextSharp.text.PageSize.B4 },
                { "B5", iTextSharp.text.PageSize.B5 },
                { "B6", iTextSharp.text.PageSize.B6 },
                { "B7", iTextSharp.text.PageSize.B7 },
                { "B8", iTextSharp.text.PageSize.B8 },
                { "B9", iTextSharp.text.PageSize.B9 },
                { "B10", iTextSharp.text.PageSize.B10 }
            };

            if (velikostiStrani.ContainsKey(velikostStraniPDF))
            {
                return velikostiStrani[velikostStraniPDF];
            }
            else
            {
                //Vrnitev defaultne velikosti strani
                return iTextSharp.text.PageSize.A4; 
            }
        }
    }
}
