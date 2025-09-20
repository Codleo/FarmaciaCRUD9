using Microsoft.EntityFrameworkCore;
using FarmaciaCRUD.Models;

namespace FarmaciaCRUD.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }

        public DbSet<ProdutosFarmaciaModel> ProdutosFarmacia { get; set; }
        //public DbSet<TipoUnidade> TipoUnidades { get; set; }

    }
}
