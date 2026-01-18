using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Loyalty.Entitys.Clases.Dtos
{
    public class FullDataUser
    {

        /// <summary>
        /// Id de usuario
        /// </summary>
        public int IdUsuario { get; set; }
        /// <summary>
        /// Email de usuario
        /// </summary>
        [Required]
        public string Email { get; set; }
        /// <summary>
        /// Contraseña de usuario
        /// </summary>
        [Required]
        public string Contrasenia { get; set; }
        /// <summary>
        /// Nombre de usuario
        /// </summary>
        [Required]
        public string Nombre { get; set; }
        /// <summary>
        /// Apellidos de usuario
        /// </summary>
        [Required]
        public string Apellidos { get; set; }
        /// <summary>
        /// Direccion del usuario
        /// </summary>
        public string Direccion { get; set; }
    }
}
