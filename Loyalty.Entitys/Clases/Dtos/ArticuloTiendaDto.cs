using System;
using System.Collections.Generic;
using System.Text;

namespace Loyalty.Entitys.Clases.Dtos
{
    public class ArticuloTiendaDto
    {
        public string Tienda { get; set; }
        public int IdTienda { get; set; }
        public string Articulo { get; set; }
        public int IdArticulo { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public string Imagen { get; set; }
    }
}
