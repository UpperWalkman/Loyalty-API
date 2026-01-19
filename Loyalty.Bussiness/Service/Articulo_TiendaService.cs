using Loyalty.Data.Clases;
using Loyalty.Entitys.Clases;
using Loyalty.Entitys.Clases.Dto;
using Loyalty.Entitys.Clases.Dtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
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
        public async Task<bool> NewArticuloWithTienda(List<ArticuloDto> dto)
        {
            // Validar tienda
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    for(int i = 0; i < dto.Count; i++)
                    {
                        var tienda = await _context.Tienda
                     .FirstOrDefaultAsync(x => x.IdTienda == dto[i].IdTienda && !x.Deleted);

                        if (tienda == null)
                            throw new Exception("Tienda no existe");

                        var relationTienda = await _context.ArticuloTienda.FirstOrDefaultAsync(x => x.IdTienda == dto[i].IdTienda && !x.Deleted);
                        if (relationTienda != null) continue;

                        var articulo = new Articulos
                        {
                            IdArticulo = dto[i].IdArticulo,
                            Codigo = dto[i].Codigo,
                            Descripcion = dto[i].Descripcion,
                            Precio = dto[i].Precio,
                            Stock = dto[i].Stock,
                            Deleted = false
                        };

                        //_context.Articulos.Add(articulo);
                        //await _context.SaveChangesAsync();

                        var relacion = new ArticuloTienda
                        {
                            IdArticulo = articulo.IdArticulo,
                            IdTienda = tienda.IdTienda,
                            Fecha = DateTime.UtcNow,
                            Deleted = false
                        };

                        _context.Set<ArticuloTienda>().Add(relacion);
                        await _context.SaveChangesAsync();
                        
                    }
                    await transaction.CommitAsync();
                    return true;
                }
                catch (Exception ex)
                {
                    Console.Write(ex.Message);
                    await transaction.RollbackAsync();
                    return false;
                }
            }
            
        }

        /// <summary>
        /// Aqui se obtiene la consulta de la tienda-articulo
        /// </summary>
        /// <param name="idArticulo"></param>
        /// <returns></returns>
        public async Task<List<Articulos>> GetTiendaAndArticulo(int idTienda)
        {
            try
            {
                //primero busco la tienda
                var tiendas = await _context.Tienda.Where(x => x.IdTienda == idTienda && !x.Deleted).ToListAsync();
                if (tiendas.Count == 0) return null;
                //ubico que relaciones hay
                var articulos = await _context.ArticuloTienda.Where(x => x.IdTienda == idTienda && !x.Deleted)
                    .Select(x => x.Articulo).Where(a => !a.Deleted).ToListAsync();

                return articulos;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        /// <summary>
        /// Aqui obtengo todos los Articulos con sus tiendas
        /// </summary>
        /// <returns></returns>
        public async Task<List<ArticuloTiendaDto>> GetAllArticulosTienda() {
            try
            {
                var data = await _context.ArticuloTienda
                    .Where(at => !at.Deleted
                        && !at.Tienda.Deleted && !at.Articulo.Deleted)
                    .Select(at => new ArticuloTiendaDto
                    {
                        Tienda = at.Tienda.Sucursal,
                        IdTienda = at.IdTienda,
                        Articulo = at.Articulo.Descripcion,
                        IdArticulo = at.IdArticulo,
                        Precio = at.Articulo.Precio,
                        Stock = at.Articulo.Stock,
                        Imagen = at.Articulo.Imagen
                    }).ToListAsync();

                return data;
            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
                return null;
            }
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
