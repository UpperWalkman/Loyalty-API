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
    public class ClienteArticuloService
    {
        private readonly LoyaltyDbContext _context;

        public ClienteArticuloService(LoyaltyDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Creacion de cliente articulo
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<bool> CreateClienteArticulo(List<ClienteArticuloDto> dto)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    for(int i = 0; i < dto.Count; i++)
                    {
                        var cliente = await _context.Clientes
                    .FirstOrDefaultAsync(c => c.IdCliente == dto[i].IdCliente && !c.Deleted);

                        if (cliente == null)
                            throw new Exception("Cliente no existe");

                        var articulo = await _context.Articulos
                            .FirstOrDefaultAsync(a => a.IdArticulo == dto[i].IdArticulo && !a.Deleted);

                        if (articulo == null)
                            throw new Exception("Artículo no existe");

                        //aqui voy a restar el stock
                        int nuevoStock = articulo.Stock - dto[i].Cantidad;
                        articulo.Stock = nuevoStock;

                        await _context.SaveChangesAsync();

                        var relacion = new ClienteArticulo
                        {
                            IdCliente = cliente.IdCliente,
                            IdArticulo = articulo.IdArticulo,
                            Fecha = DateTime.UtcNow,
                            Deleted = false
                        };

                        _context.Set<ClienteArticulo>().Add(relacion);
                        await _context.SaveChangesAsync();
                    }

                    await transaction.CommitAsync();
                    return true;
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    return false;
                }
            }
        }

        /// <summary>
        /// Aqui se obtiene la consulta de la relacion Cliente por articulo
        /// </summary>
        /// <param name="idArticulo"></param>
        /// <returns></returns>
        public async Task<List<ClienteArticulo>> GetClientesByArticulo(int idArticulo)
        {
            return await _context.Set<ClienteArticulo>()
                .Include(x => x.Cliente)
                .Where(x => x.IdArticulo == idArticulo && !x.Deleted)
                .ToListAsync();
        }

        /// <summary>
        /// Aqui se obtiene la consulta de la relacion Articulos por cliente
        /// </summary>
        /// <param name="idCliente"></param>
        /// <returns></returns>
        public async Task<List<ClienteArticulo>> GetArticulosByCliente(int idCliente)
        {
            return await _context.Set<ClienteArticulo>()
                .Include(ca => ca.Articulo)
                .Where(ca => ca.IdCliente == idCliente && !ca.Deleted)
                .ToListAsync();
        }

        /// <summary>
        /// aqui se elimina la relacion del cliente-articulo
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> DeleteClienteArticulo(int idClienteArticulo)
        {
            var relacion = await _context.Set<ClienteArticulo>()
                .FirstOrDefaultAsync(x => x.IdClienteArticulo == idClienteArticulo && !x.Deleted);

            if (relacion == null)
                return false;

            relacion.Deleted = true;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
