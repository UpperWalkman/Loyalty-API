using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Text;

namespace Loyalty.Entitys.Clases
{
    /// <summary>
    /// Clase de entidades para articulos
    /// </summary>
    public class Articulos
    {
        /// <summary>
        /// Id del articulo
        /// </summary>
        /// 
        [Key]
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
        /// Stock del articulo
        /// </summary>
        public int Stock { get; set; }
        /// <summary>
        /// Estado de registro
        /// </summary>
        public bool Deleted { get; set; }

        /// <summary>
        /// Colección de datos de tabla ArticuloTienda
        /// </summary>
        public ICollection<ArticuloTienda> ArticuloTiendas { get; set; }

        /// <summary>
        /// Colección de datos de tabla ClienteArticulos
        /// </summary>
        public ICollection<ClienteArticulo> ClienteArticulos { get; set; }
    }
}
