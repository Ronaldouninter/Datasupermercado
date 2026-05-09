using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Datasupermercado.Form1;

namespace Datasupermercado
{
    public partial class Agregar : Form
    {
        public Agregar()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Producto p = new Producto();

            p.Id = Datos.ListaProductos.Count + 1;

            p.Nombre = Textbnombre.Text;

            p.Precio = Convert.ToDouble(Textbprecio.Text);

            p.Stock = Convert.ToInt32(TextbStock.Text);

            Datos.ListaProductos.Add(p);

            MessageBox.Show("Producto agregado");

            this.Close();

            this.BackColor = Color.WhiteSmoke;

            button1.BackColor = Color.LimeGreen;

            button1.ForeColor = Color.White;

            button1.FlatStyle = FlatStyle.Flat;

            button1.FlatAppearance.BorderSize = 0;

            button1.Font = new Font("Segoe UI", 10, FontStyle.Bold);





        }
    }
}
