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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Datasupermercado
{
    public partial class Borrar : Form
    {
        public Borrar()
        {
            InitializeComponent();
        }

        private void Btnborrar_Click(object sender, EventArgs e)
        {

            int id = Convert.ToInt32(textbBorrar.Text);

            Producto productoEliminar = null;

            foreach (Producto p in Datos.ListaProductos)
            {
                if (p.Id == id)
                {
                    productoEliminar = p;
                }
            }

            if (productoEliminar != null)
            {
                Datos.ListaProductos.Remove(productoEliminar);

                MessageBox.Show("Producto eliminado");

                this.Close();
            }
            else
            {
                MessageBox.Show("No existe el ID");
            }

            this.BackColor = Color.WhiteSmoke;

            Btnborrar.BackColor = Color.IndianRed;

            Btnborrar.ForeColor = Color.White;

            Btnborrar.FlatStyle = FlatStyle.Flat;
            Btnborrar.FlatAppearance.BorderSize = 0;

            Btnborrar.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);
        }
    }
}

