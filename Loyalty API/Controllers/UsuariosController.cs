using Loyalty.Bussiness.Service;
using Loyalty.Entitys.Clases.Dtos;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Loyalty_API.Controllers
{
    /// <summary>
    /// Controlador usuarios
    /// </summary>
    [ApiController]
    [Route("api/usuarios/")]
    public class UsuariosController : ControllerBase
    {
        private readonly UsuariosService _service;

        /// <summary>
        /// Servicio de Usuarios
        /// </summary>
        /// <param name="service"></param>
        public UsuariosController(UsuariosService service) 
        {
            _service = service;
        }

        /// <summary>
        /// Aqui se obtiene la verificacion del usuario existente en BD
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("GetAuthUser")]
        public async Task<IActionResult> GetAuthUser([FromBody] AuthUserDto dto)
        {
            var clientes = await _service.AuthUser(dto);
            return Ok(clientes);
        }

        /// <summary>
        /// Aqui se registran nuevos usarios-clientes
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("RegisterUser")]
        public async Task<IActionResult> NewUsuario([FromBody] UsuarioDto dto)
        {
            var result = await _service.InsertNewUser(dto);
            return Ok(result);
        }

        /// <summary>
        /// Aqui se actualizan los datos del usario-cliente
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("UpdateUser")]
        public async Task<IActionResult> UpdateUsuario([FromBody] UsuarioDto dto)
        {
            var result = await _service.UpdateUsuario(dto);
            return Ok(result);
        }
        /// <summary>
        /// Se elimina el Usuario en BD
        /// </summary>
        /// <param name="idUsuario"></param>
        /// <returns></returns>
        [HttpPost("DeleteUser")]
        public async Task<IActionResult> DeleteUsuario([FromBody] int idUsuario)
        {
            var result = await _service.DeleteUsuario(idUsuario);
            return Ok(result);
        }
    }
}
