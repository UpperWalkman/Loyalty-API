using Loyalty.Data.Clases;
using Loyalty.Entitys.Clases;
using Loyalty.Entitys.Clases.Dto;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Loyalty.Bussiness.Service
{
    public class Articulo_TiendaService
    {
        private readonly LoyaltyDbContext _context;

        public Articulo_TiendaService(LoyaltyDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Logica para agregar la relación del articulo con la tienda
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<Articulos> NewArticuloWithTienda(ArticuloDto dto)
        {
            // Validar tienda
            var tienda = await _context.Tienda
                .FirstOrDefaultAsync(x => x.IdTienda == dto.IdTienda && !x.Deleted);

            if (tienda == null)
                throw new Exception("Tienda no existe");

            var articulo = new Articulos
            {
                Codigo = dto.Codigo,
                Descripcion = dto.Descripcion,
                Precio = dto.Precio,
                Stock = dto.Stock,
                Deleted = false
            };

            _context.Articulos.Add(articulo);
            await _context.SaveChangesAsync();

            var relacion = new ArticuloTienda
            {
                IdArticulo = articulo.IdArticulo,
                IdTienda = tienda.IdTienda,
                Fecha = DateTime.UtcNow,
                Deleted = false
            };

            _context.Set<ArticuloTienda>().Add(relacion);
            await _context.SaveChangesAsync();

            return articulo;
        }

        /// <summary>
        /// Aqui se obtiene la consulta de la tienda-articulo
        /// </summary>
        /// <param name="idArticulo"></param>
        /// <returns></returns>
        public async Task<List<ArticuloTienda>> GetTiendaByArticulo(int idTienda)
        {
            return await _context.Set<ArticuloTienda>()
                .Include(x => x.Tienda)
                .Where(x => x.IdTienda == idTienda && !x.Deleted)
                .ToListAsync();
        }

        /// <summary>
        /// aqui se elimina la relacion del articulo-tienda
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> DeleteClienteArticulo(int idArticuloTienda)
        {
            var relacion = await _context.Set<ArticuloTienda>()
                .FirstOrDefaultAsync(x => x.IdArticuloTienda == idArticuloTienda && !x.Deleted);

            if (relacion == null)
                return false;

            relacion.Deleted = true;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
