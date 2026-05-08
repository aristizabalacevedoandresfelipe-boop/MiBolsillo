using Microsoft.EntityFrameworkCore;
using MiBolsillo.Api.Models;

namespace MiBolsillo.Api.Repository
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuario { get; set; }
        public DbSet<Categoria> Categoria { get; set; }
        public DbSet<Presupuesto> Presupuesto { get; set; }
        public DbSet<Transaccion> Transaccion { get; set; }
    }
}