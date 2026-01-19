using Loyalty.Entitys.Clases;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Loyalty.Data.Clases
{
    /// <summary>
    /// conexion a tablas
    /// </summary>
    public class LoyaltyDbContext : DbContext
    {
        public LoyaltyDbContext(DbContextOptions<LoyaltyDbContext> options) : base(options) { }

        public DbSet<Clientes> Clientes { get; set; }
        public DbSet<Tienda> Tienda { get; set; }
        public DbSet<Articulos> Articulos { get; set; }
        public DbSet<Usuarios> Usuarios { get; set; }
        public DbSet<ArticuloTienda> ArticuloTienda { get; set; }
        public DbSet<ClienteArticulo> ClienteArticulos { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Articulos>()
                .HasKey(x => x.IdArticulo);

            modelBuilder.Entity<Clientes>()
                .HasKey(x => x.IdCliente);

            modelBuilder.Entity<Tienda>()
                .HasKey(x => x.IdTienda);

            modelBuilder.Entity<ArticuloTienda>()
                .HasKey(x => x.IdArticuloTienda);

            modelBuilder.Entity<ArticuloTienda>()
                .HasOne(x => x.Articulo)
                .WithMany(x => x.ArticuloTiendas)
                .HasForeignKey(x => x.IdArticulo);

            modelBuilder.Entity<ArticuloTienda>()
                .HasOne(x => x.Tienda)
                .WithMany(x => x.ArticuloTiendas)
                .HasForeignKey(x => x.IdTienda);

            modelBuilder.Entity<ClienteArticulo>()
                .HasKey(ca => ca.IdClienteArticulo);

            modelBuilder.Entity<ClienteArticulo>()
                .HasOne(ca => ca.Cliente)
                .WithMany(c => c.ClienteArticulos)
                .HasForeignKey(ca => ca.IdCliente);

            modelBuilder.Entity<ClienteArticulo>()
                .HasOne(ca => ca.Articulo)
                .WithMany(a => a.ClienteArticulos)
                .HasForeignKey(ca => ca.IdArticulo);

            modelBuilder.Entity<Usuarios>()
                .HasIndex(x => x.Email)
                .IsUnique();

            modelBuilder.Entity<Usuarios>()
                .HasOne(x => x.Clientes)
                .WithOne(x => x.Usuario)
                .HasForeignKey<Usuarios>(x => x.IdCliente)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
