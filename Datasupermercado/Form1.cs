using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Datasupermercado
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public class Producto
        {
            public int Id { get; set; }

            public string Nombre { get; set; }

            public double Precio { get; set; }

            public int Stock { get; set; }
        }
        public void ActualizarGrid()
        {
           DATASUPER.DataSource = null;

            DATASUPER.DataSource = Datos.ListaProductos;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
          ActualizarGrid();

            DATASUPER.EnableHeadersVisualStyles = false;

            DATASUPER.ColumnHeadersDefaultCellStyle.BackColor =
                Color.ForestGreen;

            DATASUPER.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            DATASUPER.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            DATASUPER.DefaultCellStyle.Font =
                new Font("Segoe UI", 10);

            DATASUPER.AlternatingRowsDefaultCellStyle.BackColor =
                Color.Honeydew;

        
            this.BackColor = Color.WhiteSmoke;

          
            menuStrip1.BackColor = Color.ForestGreen;
            menuStrip1.ForeColor = Color.White;
        }

        private void agregarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Agregar frm = new Agregar();

            frm.ShowDialog();

            ActualizarGrid();

            this.BackColor = Color.WhiteSmoke;

            this.BackColor = Color.WhiteSmoke;

        }

        private void editarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Editar frm = new Editar();

            frm.ShowDialog();

            ActualizarGrid();
        }

        private void borrarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Borrar frm = new Borrar();

            frm.ShowDialog();

            ActualizarGrid();
        }
    } 
}

