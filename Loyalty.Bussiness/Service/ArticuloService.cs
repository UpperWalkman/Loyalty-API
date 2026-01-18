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
    public class ArticuloService
    {
        private readonly LoyaltyDbContext _context;

        public ArticuloService(LoyaltyDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Consulta general de la tabla Articulos
        /// </summary>
        /// <returns></returns>
        public async Task<List<Articulos>> GetArticulo()
        {
            var cliente = await _context.Articulos.Where(c => !c.Deleted)
                       .ToListAsync();
            return cliente;
        }

        /// <summary>
        /// Consulta de la tabla articulos por medio de su Id
        /// </summary>
        /// <param name="IdArticulo"></param>
        /// <returns></returns>
        public async Task<List<Articulos>> GetArticuloById(int IdArticulo)
        {
            return await _context.Articulos.Where(x => x.IdArticulo == IdArticulo && !x.Deleted)
                       .ToListAsync();
        }

        /// <summary>
        /// Agrega un nuevo articulo en BD
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Articulos> InsertNewArticulo(Articulos request)
        {
            _context.Articulos.Add(request);
            await _context.SaveChangesAsync();
            return request;
        }

        /// <summary>
        /// Actualiza los datos de un articulo
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Articulos> UpdateArticulo(Articulos request)
        {
            var articulo = await _context.Articulos.FirstOrDefaultAsync(x => x.IdArticulo == request.IdArticulo && !x.Deleted);

            if (articulo == null)
                return null;

            articulo.Codigo = request.Codigo;
            articulo.Descripcion = request.Descripcion;
            articulo.Precio = request.Precio;
            articulo.Imagen = request.Imagen;
            articulo.Stock = request.Stock;

            await _context.SaveChangesAsync();
            return articulo;
        }

        /// <summary>
        /// Elimino a un articulo
        /// </summary>
        /// <param name="IdArticulo"></param>
        /// <returns></returns>
        public async Task<bool> DeleteArticulo(int IdArticulo)
        {
            var articulo = await _context.Articulos.FindAsync(IdArticulo);
            if (articulo == null) return false;

            articulo.Deleted = true;
            var deleted = await _context.SaveChangesAsync();

            if (deleted != 0)
                return true;
            return false;
        }
    }
}
