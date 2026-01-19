using Loyalty.Bussiness.Service;
using Loyalty.Entitys.Clases;
using Loyalty.Entitys.Clases.Dto;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using System.IO;

namespace Loyalty_API.Controllers
{
    /// <summary>
    /// Controlador articulo
    /// </summary>
    [ApiController]
    [Route("api/articulo/")]
    public class ArticuloController : ControllerBase
    {

        private readonly ArticuloService _service;
        private readonly IWebHostEnvironment _enviroment;

        /// <summary>
        /// Servicio para articulo
        /// </summary>
        /// <param name="service"></param>
        public ArticuloController(ArticuloService service, IWebHostEnvironment environment)
        {
            _service = service;
            _enviroment = environment;
        }

        /// <summary>
        /// aqui obtengo todos los articulos
        /// </summary>
        /// <returns></returns>
        [HttpGet("getAllArticulos")]
        public async Task<IActionResult> GetAllArticulos()
        {
            var result = await _service.GetArticulo();
            return Ok(result);
        }

        /// <summary>
        /// Agrega un nuevo articulo
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("NewArticulo")]
        public async Task<IActionResult> NewArticulo([FromBody] ArticuloDto dto)
        {
            var result = await _service.InsertNewArticulo(dto);
            return Ok(result);
        }

        /// <summary>
        /// Se actualiza datos del articulo
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("UpdateArticulo")]
        public async Task<IActionResult> UpdateArticulo([FromBody] ArticuloDto dto)
        {
            var result = await _service.UpdateArticulo(dto);
            return Ok(result);
        }

        /// <summary>
        /// Se elimina el registro de un articulo
        /// </summary>
        /// <param name="idArticulo"></param>
        /// <returns></returns>
        [HttpDelete("DeleteArticulo/{idArticulo}")]
        public async Task<IActionResult> DeleteArticulo([FromRoute]int idArticulo)
        {
            var result = await _service.DeleteArticulo(idArticulo);
            return Ok(result);
        }
        /// <summary>
        /// aqui se visualiza la imagen del articulo por medio del id del articulo
        /// </summary>
        /// <param name="idArticulo"></param>
        /// <returns></returns>
        [HttpGet("ViewImage/{idArticulo}")]
        public async Task<IActionResult> ViewImage(int idArticulo)
        {
            var result = await _service.ViewImage(idArticulo);
            var filePath = Path.Combine(_enviroment.WebRootPath, "images", result);
            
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
            return Ok(new { result, ImagenBase64 = base64Url });
        }

    }
}
