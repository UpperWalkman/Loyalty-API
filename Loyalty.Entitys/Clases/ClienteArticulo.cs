using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations.Schema;

namespace Loyalty.Entitys.Clases
{
    [Table("Cliente_Articulo")]
    public class ClienteArticulo
    {
        /// <summary>
        /// Id para Cliente-Articulo
        /// </summary>
        public int IdClienteArticulo { get; set; }
        /// <summary>
        /// Llave foranea del cliente
        /// </summary>
        public int IdCliente { get; set; }
        /// <summary>
        /// Clase de entidades para cliente
        /// </summary>
        public Clientes Cliente { get; set; }
        /// <summary>
        /// Llave foranea del articulo
        /// </summary>
        public int IdArticulo { get; set; }
        /// <summary>
        /// Clase de entidades para articulo
        /// </summary>
        public Articulos Articulo { get; set; }
        /// <summary>
        /// fecha de relacion cliente-articulo
        /// </summary>
        public DateTime Fecha { get; set; }
        /// <summary>
        /// Estado de registro
        /// </summary>
        public bool Deleted { get; set; }
    }

}

