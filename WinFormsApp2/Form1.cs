using System;
using System.Globalization;
using System.ComponentModel;
using System.Threading;
using System.Windows.Forms;
using System.Diagnostics;

namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void ChangeLanguage(string lang)
        {
            Thread.CurrentThread.CurrentUICulture = new CultureInfo(lang);
            Thread.CurrentThread.CurrentCulture = new CultureInfo(lang);

            ComponentResourceManager resources = new ComponentResourceManager(typeof(Form1));
            ;

            foreach (Control c in this.Controls)
            {
                resources.ApplyResources(c, c.Name);
            }

            resources.ApplyResources(this, "$this");
            TSDD_Language.Text = resources.GetString("TSDD_Language.Text");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void TSMI_English_Click(object sender, EventArgs e)
        {
            ChangeLanguage("en");

        }

        private void TSMI_Ukrainian_Click(object sender, EventArgs e)
        {
            ChangeLanguage("uk");
        }

        private void toolStripStatusLabel1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripStatusLabel1_Click_1(object sender, EventArgs e)
        {

        }
    }


    namespace WinFormsApp2
    {
        [DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
        public partial class Form1 : Form
        {
            public Form1()
            {
                
            }
 
                private void Form1_Load(object sender, EventArgs e)
            {

            }

            private string GetDebuggerDisplay()
            {
                return ToString();
            }
        }
    }
}




