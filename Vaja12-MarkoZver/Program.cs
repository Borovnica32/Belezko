using System;
using System.Linq;
using System.Windows.Forms;
using Vaja12_MarkoZver;

namespace YourNamespace
{
    static class Program
    {
        private static int openForms = 0;

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var mainForm = new Form1();
            openForms++;
            mainForm.FormClosed += MainForm_FormClosed;
            mainForm.Show();

            Application.Run();
        }

        private static void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            openForms--;
            if (openForms == 0)
            {
                Application.ExitThread();
            }
        }

        public static void RegisterNewForm(Form form)
        {
            openForms++;
            form.FormClosed += (s, e) =>
            {
                openForms--;
                if (openForms == 0)
                {
                    Application.ExitThread();
                }
            };
        }
    }
}
