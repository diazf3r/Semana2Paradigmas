using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Semana2Paradigmas.vista
{
    public partial class agregar : Form
    {
        List<modelo.Producto> L_P = new List<modelo.Producto>();
        public agregar()
        {
            InitializeComponent();
        }

        private void agregar_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            L_P.Add(new modelo.Producto(txtCodigo.Text, txtNombre.Text, Convert.ToDouble(nPrecio.Value.ToString()), Convert.ToDouble(nStock.Value.ToString())));

            txtCodigo.Clear();
            txtNombre.Clear();
            nPrecio.Value = 0;
            nStock.Value = 0;

            this.dgv.DataSource = null;
            this.dgv.DataSource = L_P;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {

            this.dgv.DataSource = L_P.ToList();
        }

        private void txtCodigo_TextChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (!L_P.Any())
            {
                MessageBox.Show("No hay productos en la lista.");
            }
            var producto = L_P.OrderByDescending(x => x.precio).FirstOrDefault();
            MessageBox.Show($"Producto más caro: {producto.nombre} - Precio: {producto.precio}");
            this.dgv.DataSource = null;
            this.dgv.DataSource = producto;
            this.dgv.Refresh();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (!L_P.Any())
            {
                MessageBox.Show("No hay productos en la lista.");
            }
            var producto = L_P.OrderBy(x => x.precio).FirstOrDefault();
            MessageBox.Show($"Producto más barato: {producto.nombre} - Precio: {producto.precio}");
            this.dgv.DataSource = null;
            this.dgv.DataSource = producto;
            this.dgv.Refresh();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (!L_P.Any())
            {
                MessageBox.Show("No hay productos en la lista.");
            }

            var promedio = L_P.Average(x => x.precio);
            MessageBox.Show($"Precio promedio: {promedio}");

        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (!L_P.Any())
            {
                MessageBox.Show("No hay productos en la lista.");
            }

            this.dgv.DataSource = L_P.OrderBy(x => x.precio).ToList();
            this.dgv.Refresh();

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (!L_P.Any())
            {
                MessageBox.Show("No hay productos en la lista.");
            }

            var busqueda = L_P.Where(x => x.nombre.Contains(textBox1.Text)).ToList();
            this.dgv.DataSource = busqueda;
        }
    }
}
