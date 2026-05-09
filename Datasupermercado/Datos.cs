using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Datasupermercado.Form1;

namespace Datasupermercado
{
    internal class Datos
    {
        public static List<Producto> ListaProductos = new List<Producto>()
           {
                new Producto()
                {
                    Id = 1,
                    Nombre = "Leche",
                    Precio = 28.50,
                    Stock = 20
                },

                new Producto()
                {
                    Id = 2,
                    Nombre = "Pan",
                    Precio = 15.00,
                    Stock = 30
                },

                new Producto()
                {
                    Id = 3,
                    Nombre = "Huevos",
                    Precio = 52.00,
                    Stock = 15
                },

                new Producto()
                {
                    Id = 4,
                    Nombre = "Refresco",
                    Precio = 22.00,
                    Stock = 40
                },

                new Producto()
                {
                    Id = 5,
                    Nombre = "Arroz",
                    Precio = 31.50,
                    Stock = 18
                }
           };
    }
}
