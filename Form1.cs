using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PracticaMenuStrip
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void miNuevo_Click(object sender, EventArgs e)
        {
            txtEditor.Clear();
        }

        private void miSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void miAjuste_Click(object sender, EventArgs e)
        {
            txtEditor.WordWrap = miAjuste.Checked;
        }
    }
}
