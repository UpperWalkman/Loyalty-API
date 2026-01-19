using Loyalty.Bussiness.Service;
using Loyalty.Entitys.Clases.Dto;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Loyalty_API.Controllers
{
    /// <summary>
    /// Controlador tienda
    /// </summary>
    [ApiController]
    [Route("api/clientearticulo/")]
    public class ClienteArticuloController : ControllerBase
    {
        private readonly ClienteArticuloService _service;

        /// <summary>
        /// Servicio para Articulo-clientes
        /// </summary>
        /// <param name="service"></param>
        public ClienteArticuloController(ClienteArticuloService service)
        {
            _service = service;
        }

        /// <summary>
        /// Aqui se agrega la relación de un nuevo cliente-articulo
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("NewClienteArticulo")]
        public async Task<IActionResult> NewClienteArticulo([FromBody] List<ClienteArticuloDto> dto)
        {
            var result = await _service.CreateClienteArticulo(dto);
            return Ok(result);
        }

        /// <summary>
        /// Aqui se obtiene la consulta de la relacion de los clientes relacionados al articulo por el Id
        /// </summary>
        /// <param name="idArticulo"></param>
        /// <returns></returns>
        [HttpGet("cliente/{idArticulo}")]
        public async Task<IActionResult> GetClienteByIdArticulo(int idArticulo)
        {
            var result = await _service.GetClientesByArticulo(idArticulo);
            return Ok(result);
        }

        /// <summary>
        /// Aqui se obtiene la consulta de la relacion de los articulos relacionados al cliente por el Id
        /// </summary>
        /// <param name="idCliente"></param>
        /// <returns></returns>
        [HttpGet("cliente/{idCliente}")]
        public async Task<IActionResult> GetArticuloByIdCliente(int idCliente)
        {
            var result = await _service.GetArticulosByCliente(idCliente);
            return Ok(result);
        }

        /// <summary>
        /// Aqui se elimina la relacion cliente-articulo
        /// </summary>
        /// <param name="idClienteArticulo"></param>
        /// <returns></returns>
        [HttpDelete("{idClienteArticulo}")]
        public async Task<IActionResult> Delete(int idClienteArticulo)
        {
            var deleted = await _service.DeleteClienteArticulo(idClienteArticulo);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
