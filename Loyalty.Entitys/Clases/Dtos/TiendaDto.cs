using System;
using System.Collections.Generic;
using System.Text;

namespace Loyalty.Entitys.Clases.Dto
{
    public class TiendaDto
    {
        /// <summary>
        /// Id de la Tienda
        /// </summary>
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
    }
}
