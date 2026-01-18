using Loyalty.Bussiness.Service;
using Loyalty.Entitys.Clases;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Loyalty_API.Controllers
{
    /// <summary>
    /// Controlador clientes
    /// </summary>
    [ApiController]
    [Route("api/clientes/")]
    public class ClientesController : ControllerBase
    {
        private readonly ClienteService _service;

        /// <summary>
        /// Servicio para clientes
        /// </summary>
        /// <param name="service"></param>
        public ClientesController(ClienteService service)
        {
            _service = service;
        }

        /// <summary>
        /// Obtiene todos los clientes
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetClient")]
        public async Task<IActionResult> Get()
        {
            var clientes = await _service.GetClientes();
            return Ok(clientes);
        }

        /// <summary>
        /// Obtiene clientes en especifico por su Id
        /// </summary>
        /// <param name="idCliente"></param>
        /// <returns></returns>
        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById([FromBody] int idCliente)
        {
            var clientes = await _service.GetClientesById(idCliente);
            return Ok(clientes);
        }

        /// <summary>
        /// Agregar un nuevo cliente en BD
        /// </summary>
        /// 
        [HttpPost("NewClient")]
        public async Task<IActionResult> NewClient([FromBody] Clientes clientes)
        {
            var cliente = await _service.InsertNewClient(clientes);
            return Ok(cliente);
        }

        /// <summary>
        /// Actualizo los datos de un cliente en BD
        /// </summary>
        /// 
        [HttpPost("UpdateClient")]
        public async Task<IActionResult> UpdateClient([FromBody] Clientes clientes)
        {
            var cliente = await _service.UpdateClient(clientes);
            return Ok(cliente);
        }

        /// <summary>
        /// Elimino el cliente en BD
        /// </summary>
        /// 
        [HttpPost("DeleteClient")]
        public async Task<IActionResult> DeleteClient([FromBody] int idCliente)
        {
            var cliente = await _service.DeleteClient(idCliente);
            return Ok(cliente);
        }
    }
}
