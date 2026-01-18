using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Loyalty.Entitys.Clases
{
    /// <summary>
    /// Clase de entidades para usuarios
    /// </summary>
    public class Usuarios
    {
        /// <summary>
        /// Id del usuario
        /// </summary>
        /// 
        [Key]
        public int IdUsuario { get; set; }
        /// <summary>
        /// Email del usuario
        /// </summary>
        /// 
        [Required]
        [MaxLength(150)]
        public string Email { get; set; }
        /// <summary>
        /// Contraseña del usuario
        /// </summary>
        /// 
        [Required]
        public string Password { get; set; }
        /// <summary>
        /// Id del cliente
        /// </summary>
        /// 
        public int IdCliente { get; set; }
        /// <summary>
        /// Datos de tabla clientes
        /// </summary>
        /// 
        [ForeignKey("IdCliente")]
        public Clientes Clientes { get; set; }
        /// <summary>
        /// Estado de registro
        /// </summary>
        public bool Deleted { get; set; }
        /// <summary>
        /// Fecha de alta de registro
        /// </summary>
        public DateTime FechaCreacion { get; set; }
    }
}
