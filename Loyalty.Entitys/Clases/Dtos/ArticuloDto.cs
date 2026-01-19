using System;
using System.Collections.Generic;
using System.Text;

namespace Loyalty.Entitys.Clases.Dto
{
    public class ArticuloDto
    {
        /// <summary>
        /// Id de la Tienda
        /// </summary>
        public int IdTienda { get; set; }
        /// <summary>
        /// Id del articulo Articulo
        /// </summary>
        public int IdArticulo { get; set; }
        /// <summary>
        /// Codigo del articulo
        /// </summary>
        public string Codigo { get; set; }
        /// <summary>
        /// Descripción del articulo
        /// </summary>
        public string Descripcion { get; set; }
        /// <summary>
        /// Precio del articulo
        /// </summary>
        public decimal Precio { get; set; }
        /// <summary>
        /// Direccion de la imagen del articulo
        /// </summary>
        public string Imagen { get; set; }
        /// <summary>
        /// bytes de la imagen
        /// </summary>
        public byte[] File { get; set; }
        /// <summary>
        /// Stock del articulo
        /// </summary>
        public int Stock { get; set; }
    }
}
