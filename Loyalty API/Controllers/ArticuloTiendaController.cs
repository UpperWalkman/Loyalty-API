using Loyalty.Bussiness.Service;
using Loyalty.Entitys.Clases.Dto;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Loyalty_API.Controllers
{
    /// <summary>
    /// Controlador tienda
    /// </summary>
    [ApiController]
    [Route("api/articulotienda/")]
    public class ArticuloTiendaController : ControllerBase
    {
        private readonly Articulo_TiendaService _service;
        private readonly IWebHostEnvironment _enviroment;

        /// <summary>
        /// Servicio articulo-tienda
        /// </summary>
        /// <param name="service"></param>
        public ArticuloTiendaController(Articulo_TiendaService service, IWebHostEnvironment environment)
        {
            _service = service;
            _enviroment = environment;
        }

        /// <summary>
        /// Se agrega la relacion articulo - tienda
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("NewArticuloTienda")]
        public async Task<IActionResult> NewArticuloTienda([FromBody] List<ArticuloDto> dto)
        {
            var articulo = await _service.NewArticuloWithTienda(dto);
            return Ok(articulo);
        }
        /// <summary>
        /// Aqui obtengo los articulos en la tienda
        /// </summary>
        /// <param name="idTienda"></param>
        /// <returns></returns>
        /// 
        [HttpGet("GetAllArticlesInStore/{idTienda}")]
        public async Task<IActionResult> GetTiendaAndArticles(int idTienda)
        {
            var result = await _service.GetTiendaAndArticulo(idTienda);
            return Ok(result);
        }
        /// <summary>
        /// Se obtienen todos los articulos de todas las tiendas
        /// </summary>
        /// <returns></returns>
        /// 
        [HttpGet("GetAllArticulosTiendas")]
        public async Task<IActionResult> GetAllArticulosTiendas()
        {
            var result = await _service.GetAllArticulosTienda();

            foreach(var item in result)
            {
                var filePath = Path.Combine(_enviroment.WebRootPath, "images", item.Imagen);

                string path = string.Empty;
                try
                {
                    var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
                    var base64 = Convert.ToBase64String(fileBytes);
                    path = base64;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                var base64Url = $"data:image/jpeg;base64,{path}";
                item.Imagen = base64Url;
            }
            
            return Ok(result);
        }
    }
}
