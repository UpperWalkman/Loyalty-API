using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Loyalty.Entitys.Clases
{
    /// <summary>
    /// Clase de entidades para Clientes
    /// </summary>
    public class Clientes
    {
        /// <summary>
        /// Id del cliente
        /// </summary>
        /// 
        [Key]
        public int IdCliente { get; set; }
        /// <summary>
        /// Nombre del cliente
        /// </summary>
        public string Nombre { get; set; }
        /// <summary>
        /// Apellidos del cliente
        /// </summary>
        public string Apellidos { get; set; }
        /// <summary>
        /// Dirección del cliente
        /// </summary>
        public string Direccion { get; set; }
        /// <summary>
        /// Estado de registro
        /// </summary>
        public bool Deleted { get; set; }
        /// <summary>
        /// Colección de datos de tabla ClienteArticulos
        /// </summary>
        public ICollection<ClienteArticulo> ClienteArticulos { get; set; }
        /// <summary>
        /// Datos de usuario
        /// </summary>
        public Usuarios Usuario { get; set; }
    }
}
