using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GoGreen
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        public void IncarcaFormularInPanel(Form formularNou)
        {
            if (this.panelCentral.Controls.Count > 0)
                this.panelCentral.Controls.RemoveAt(0);

            formularNou.TopLevel = false;
            formularNou.FormBorderStyle = FormBorderStyle.None;
            formularNou.Dock = DockStyle.Fill;

            this.panelCentral.Controls.Add(formularNou);
            this.panelCentral.Tag = formularNou;
            formularNou.Show();
        }

    }
}
