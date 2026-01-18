using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Text;
using Loyalty.Data.Clases;
using Loyalty.Entitys.Clases;
using System.Linq;
using System.Threading.Tasks;

namespace Loyalty.Bussiness.Service
{
    public class ClienteService
    {
        private readonly LoyaltyDbContext _context;

        public ClienteService(LoyaltyDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Consulta general de la tabla Clientes
        /// </summary>
        /// <returns></returns>
        public async Task<List<Clientes>> GetClientes()
        {
            var cliente = await _context.Clientes.Where(x => !x.Deleted)
                       .ToListAsync();
            return cliente;
        }

        /// <summary>
        /// Consulta de la tabla clientes por medio de su Id
        /// </summary>
        /// <param name="IdCliente"></param>
        /// <returns></returns>
        public async Task<List<Clientes>> GetClientesById(int IdCliente)
        {
            return await _context.Clientes.Where(x => x.IdCliente == IdCliente && !x.Deleted)
                       .ToListAsync();
        }

        /// <summary>
        /// Agrega un nuevo cliente en BD
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Clientes> InsertNewClient(Clientes request)
        {
            _context.Clientes.Add(request);
            await _context.SaveChangesAsync();
            return request;
        }

        /// <summary>
        /// Actualiza los datos de un cliente
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Clientes> UpdateClient(Clientes request)
        {
            var cliente = await _context.Clientes.FirstOrDefaultAsync(x => x.IdCliente == request.IdCliente && !x.Deleted);

            if (cliente == null)
                return null;

            cliente.Nombre = request.Nombre;
            cliente.Apellidos = request.Apellidos;
            cliente.Direccion = request.Direccion;

            await _context.SaveChangesAsync();
            return cliente;
        }

        /// <summary>
        /// Elimino a un cliente
        /// </summary>
        /// <param name="IdCliente"></param>
        /// <returns></returns>
        public async Task<bool> DeleteClient(int IdCliente)
        {
            var cliente = await _context.Clientes.FindAsync(IdCliente);
            if (cliente == null) return false;

            cliente.Deleted = true;
            var deleted = await _context.SaveChangesAsync();

            if (deleted != 0)
                return true;
            return false;
        }
    }
}
