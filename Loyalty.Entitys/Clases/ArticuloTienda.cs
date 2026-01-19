using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Loyalty.Entitys.Clases
{
    /// <summary>
    /// Clase de entidades para Articulo-Tienda
    /// </summary>
    [Table("Articulo_Tienda")]
    public class ArticuloTienda
    {
        /// <summary>
        /// Id para Articulo-Tienda
        /// </summary>
        /// 
        [Key]
        public int IdArticuloTienda { get; set; }

        /// <summary>
        /// Llave foraena del articulo
        /// </summary>
        public int IdArticulo { get; set; }
        /// <summary>
        /// Clase de entidades para articulo
        /// </summary>
        public Articulos Articulo { get; set; }

        /// <summary>
        /// llave foranea para tienda
        /// </summary>
        public int IdTienda { get; set; }
        /// <summary>
        /// Clase de entidades para tienda
        /// </summary>
        public Tienda Tienda { get; set; }
        /// <summary>
        /// fecha de relacion articulo-tienda
        /// </summary>
        public DateTime Fecha { get; set; }
        /// <summary>
        /// Estado de registro
        /// </summary>
        public bool Deleted { get; set; }
    }
}
