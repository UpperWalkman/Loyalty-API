using System;
using System.Collections.Generic;
using System.Text;

namespace Loyalty.Entitys.Clases.Dto
{
    public class ClienteArticuloDto
    {
        /// <summary>
        /// Id del cliente
        /// </summary>
        public int IdCliente { get; set; }
        /// <summary>
        /// Id del cliente
        /// </summary>
        public int IdArticulo { get; set; }
        /// <summary>
        /// Id de la tienda
        /// </summary>
        public int IdTienda { get; set; }
        /// <summary>
        /// stock de los articulos
        /// </summary>
        public int Stock { get; set; }
        /// <summary>
        /// Cantidad de los articulos
        /// </summary>
        public int Cantidad { get; set; }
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
    }
}
