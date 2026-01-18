using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Loyalty.Entitys.Clases
{
    /// <summary>
    /// Clase de entidades para tienda
    /// </summary>
    public class Tienda
    {
        /// <summary>
        /// Id de la tienda
        /// </summary>
        /// 
        [Key]
        public int IdTienda { get; set; }
        /// <summary>
        /// Nombre de la sucursal
        /// </summary>
        public string Sucursal { get; set; }
        /// <summary>
        /// Direccion de la sucursal
        /// </summary>
        public string Direccion { get; set; }
        /// <summary>
        /// Estado de registro
        /// </summary>
        public bool Deleted { get; set; }

        /// <summary>
        /// Colección de datos de tabla ArticuloTienda
        /// </summary>
        public ICollection<ArticuloTienda> ArticuloTiendas { get; set; }
    }
}
