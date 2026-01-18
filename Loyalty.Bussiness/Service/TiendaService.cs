using Loyalty.Data.Clases;
using Loyalty.Entitys.Clases;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Loyalty.Bussiness.Service
{
    public class TiendaService
    {
        private readonly LoyaltyDbContext _context;

        public TiendaService(LoyaltyDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Consulta general de la tabla tienda
        /// </summary>
        /// <returns></returns>
        public async Task<List<Tienda>> GetTienda()
        {
            var tienda = await _context.Tienda.Where(c => !c.Deleted)
                       .ToListAsync();
            return tienda;
        }

        /// <summary>
        /// Consulta de la tabla Tienda por medio de su Id
        /// </summary>
        /// <param name="IdTienda"></param>
        /// <returns></returns>
        public async Task<List<Tienda>> GetTiendaById(int IdTienda)
        {
            return await _context.Tienda.Where(c => c.IdTienda == IdTienda && !c.Deleted)
                       .ToListAsync();
        }

        /// <summary>
        /// Agrega un nuevo registro en la tabla Tienda en BD
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Tienda> InsertNewTienda(Tienda request)
        {
            _context.Tienda.Add(request);
            await _context.SaveChangesAsync();
            return request;
        }

        /// <summary>
        /// Actualiza los datos de la tabla tienda
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Tienda> UpdateTienda(Tienda request)
        {
            var tienda = await _context.Tienda.FirstOrDefaultAsync(c => c.IdTienda == request.IdTienda && !c.Deleted);

            if (tienda == null)
                return null;

            tienda.Sucursal = request.Sucursal;
            tienda.Direccion = request.Direccion;

            await _context.SaveChangesAsync();
            return tienda;
        }

        /// <summary>
        /// Elimino un registro en la tienda
        /// </summary>
        /// <param name="IdTienda"></param>
        /// <returns></returns>
        public async Task<bool> DeleteTienda(int IdTienda)
        {
            var tienda = await _context.Tienda.FindAsync(IdTienda);
            if (tienda == null) return false;

            tienda.Deleted = true;
            var deleted = await _context.SaveChangesAsync();

            if (deleted != 0)
                return true;
            return false;
        }
    }
}
