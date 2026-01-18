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
    [Route("api/articulotienda")]
    public class ArticuloTiendaController : ControllerBase
    {
        private readonly Articulo_TiendaService _service;

        /// <summary>
        /// Servicio articulo-tienda
        /// </summary>
        /// <param name="service"></param>
        public ArticuloTiendaController(Articulo_TiendaService service)
        {
            _service = service;
        }

        /// <summary>
        /// Se agrega la relacion articulo - tienda
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("NewArticuloTienda")]
        public async Task<IActionResult> NewArticuloTienda([FromBody] ArticuloDto dto)
        {
            var articulo = await _service.NewArticuloWithTienda(dto);
            return Ok(articulo);
        }
    }
}
