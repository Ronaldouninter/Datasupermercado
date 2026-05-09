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
    public partial class Editar : Form
    {
        public Editar()
        {
            InitializeComponent();
        }

        private void Btneditar_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(TextbID.Text);

            bool encontrado = false;

            foreach (Producto p in Datos.ListaProductos)
            {
                if (p.Id == id)
                {
                    p.Nombre = Textbnuevonomre.Text;

                    p.Precio = Convert.ToDouble(Textbnuevoprecio.Text);

                    p.Stock = Convert.ToInt32(textBnuevostock.Text);
                    encontrado = true;

                    break;
                }
            }

            if (encontrado)
            {
                MessageBox.Show("Producto actualizado");

                this.Close();
            }
            else
            {
                MessageBox.Show("ID no encontrado");
            }


            this.BackColor = Color.WhiteSmoke;

            Btneditar.BackColor = Color.DodgerBlue;

            Btneditar.ForeColor = Color.White;

            Btneditar.FlatStyle = FlatStyle.Flat;

            Btneditar.FlatAppearance.BorderSize = 0;            
            Btneditar.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        }



    }
}
