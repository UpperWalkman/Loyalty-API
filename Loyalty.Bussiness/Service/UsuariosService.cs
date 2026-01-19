using Loyalty.Data.Clases;
using Loyalty.Entitys.Clases;
using Loyalty.Entitys.Clases.Dtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace Loyalty.Bussiness.Service
{
    public class UsuariosService
    {
        private readonly LoyaltyDbContext _context;

        public UsuariosService(LoyaltyDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Verifico que el usuario que se esta logueando exista en la tabla Usuarios
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<ResponseAuth> AuthUser(AuthUserDto dto)
        {
            var usuario = await _context.Usuarios.Where(x => x.Email == dto.Email && x.Password == dto.Contrasenia && !x.Deleted)
                .ToListAsync();

            var response = new ResponseAuth
            {
                success = false,
                usuarios = 0
            };

            if (usuario.Count > 0)
            {
                response.success = true;
                response.usuarios = usuario[0].IdCliente;

                return response;
            }
            
            return response;
        }

        /// <summary>
        /// Agrega un nuevo usuario-cliente
        /// </summary>
        /// <param name="usuario"></param>
        /// <returns></returns>
        public async Task<bool> InsertNewUser(UsuarioDto usuario)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var cliente = new Clientes
                    {
                        Nombre = usuario.Nombre,
                        Apellidos = usuario.Apellidos,
                        Deleted = false,
                        Direccion = usuario.Direccion
                    };

                    _context.Clientes.Add(cliente);
                    await _context.SaveChangesAsync();

                    var usuarios = new Usuarios
                    {
                        Password = usuario.Contrasenia,
                        Email = usuario.Email,
                        IdCliente = cliente.IdCliente,
                        Clientes = cliente,
                        Deleted = false,
                        FechaCreacion = DateTime.Now
                    };

                    _context.Usuarios.Add(usuarios);
                    var inserted = await _context.SaveChangesAsync();

                    await transaction.CommitAsync();

                    return true;
                    
                }
                catch 
                {

                    await transaction.RollbackAsync();
                    return false;
                }
            }
            
        }


        /// <summary>
        /// Se actualiza los datos del usuario
        /// </summary>
        /// <param name="usuario"></param>
        /// <returns></returns>
        public async Task<bool> UpdateUsuario(UsuarioDto usuario)
        {
            var usuarios = await _context.Usuarios.FirstOrDefaultAsync(x => x.IdUsuario == usuario.IdUsuario && !x.Deleted);

            if(usuarios == null) return false;

            usuarios.Password = usuario.Contrasenia;
            var result = await _context.SaveChangesAsync();

            if (result == 0) return false;

            var clientes = await _context.Clientes.FirstOrDefaultAsync(x => x.IdCliente == usuarios.IdCliente && !x.Deleted);

            if(clientes == null) return false;

            clientes.Nombre = usuario.Nombre;
            clientes.Apellidos = usuario.Apellidos;
            clientes.Direccion = usuario.Direccion;

            result = await _context.SaveChangesAsync();

            if(result == 0) return false;
            return true;
        }

        /// <summary>
        /// Se elimina un usuario en especifico
        /// </summary>
        /// <param name="idUsuario"></param>
        /// <returns></returns>
        public async Task<bool> DeleteUsuario(int idUsuario)
        {
            var usuarios = await _context.Usuarios.FirstOrDefaultAsync(x => x.IdUsuario == idUsuario && !x.Deleted);

            if (usuarios == null) return false;

            usuarios.Deleted = true;

            var reult = await _context.SaveChangesAsync();

            if(reult == 0) return false;
            return true;
        }
    }
}
