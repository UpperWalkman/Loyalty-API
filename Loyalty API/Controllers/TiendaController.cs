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
    [Route("api/tienda")]
    public class TiendaController : ControllerBase
    {
        private readonly TiendaService _service;

        /// <summary>
        /// Servicio para tienda
        /// </summary>
        /// <param name="service"></param>
        public TiendaController(TiendaService service)
        {
            _service = service;
        }

        /// <summary>
        /// aqui obtengo todos las tienda
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetAllTiendas")]
        public async Task<IActionResult> GetAllArticulos()
        {
            var result = await _service.GetTienda();
            return Ok(result);
        }

        /// <summary>
        /// aqui obtengo una tienda por el Id
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetAllTiendas/{idTienda}")]
        public async Task<IActionResult> GetAllArticulos(int idTienda)
        {
            var result = await _service.GetTiendaById(idTienda);
            return Ok(result);
        }

        /// <summary>
        /// Agrega un nuevo articulo
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("NewTienda")]
        public async Task<IActionResult> NewTienda([FromBody] TiendaDto dto)
        {
            var result = await _service.InsertNewTienda(dto);
            return Ok(result);
        }

        /// <summary>
        /// Agrega un nuevo articulo
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("UpdateTienda")]
        public async Task<IActionResult> UpdateTienda([FromBody] TiendaDto dto)
        {
            var result = await _service.UpdateTienda(dto);
            return Ok(result);
        }

        /// <summary>
        /// Aqui se elimina la tienda por medio de su Id
        /// </summary>
        /// <param name="idTienda"></param>
        /// <returns></returns>
        [HttpDelete("DeleteTienda/{idTienda}")]
        public async Task<IActionResult> DeleteTienda(int idTienda)
        {
            var result = await _service.DeleteTienda(idTienda);
            return Ok(result);
        }
    }
}
