using Loyalty.Data.Clases;
using Loyalty.Entitys.Clases;
using Loyalty.Entitys.Clases.Dto;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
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
            try
            {
                var articulos = await _context.Articulos.Where(x => !x.Deleted)
                       .ToListAsync();
                return articulos;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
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
        /// aqui ubico las imagenes guardadas en la carpeta resources
        /// </summary>
        /// <param name="IdArticulo"></param>
        /// <returns></returns>
        public async Task<string> ViewImage(int IdArticulo)
        {
            var result = await _context.Articulos.Where(x => x.IdArticulo == IdArticulo && !x.Deleted)
                .Select(x => x.Imagen).FirstOrDefaultAsync();

            return result;
        }

        /// <summary>
        /// Agrega un nuevo articulo en BD
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<bool> InsertNewArticulo(ArticuloDto Dto)
        {
            string path = $"{Environment.CurrentDirectory}\\wwwroot\\images\\{Dto.Imagen}";
            File.WriteAllBytes(path, Dto.File);

            var articulo = new Articulos
            {
                Codigo = Dto.Codigo,
                Descripcion = Dto.Descripcion,
                Imagen = Dto.Imagen,
                Precio = Dto.Precio,
                Stock = Dto.Stock,
                Deleted = false
            };

            _context.Articulos.Add(articulo);
            var result = await _context.SaveChangesAsync();
            return (result > 0);
        }

        /// <summary>
        /// Actualiza los datos de un articulo
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<bool> UpdateArticulo(ArticuloDto dto)
        {
            var articulo = await _context.Articulos.FirstOrDefaultAsync(x => x.IdArticulo == dto.IdArticulo && !x.Deleted);

            if (articulo == null)
                return false;

            string path = string.Empty;
            if (dto.File != null)
            {
                path = $"{Environment.CurrentDirectory}\\Resources\\{dto.Imagen}";
                File.WriteAllBytes(path, dto.File);
                articulo.Imagen = dto.Imagen;
            }

            articulo.Codigo = dto.Codigo;
            articulo.Descripcion = dto.Descripcion;
            articulo.Precio = dto.Precio;
            articulo.Stock = dto.Stock;

            var result = await _context.SaveChangesAsync();
            return (result > 0);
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
