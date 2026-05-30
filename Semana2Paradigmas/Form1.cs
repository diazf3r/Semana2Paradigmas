using System.Collections.Generic;

namespace Semana2Paradigmas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void agregarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            vista.agregar forma = new vista.agregar();
            forma.MdiParent = this;
            forma.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
