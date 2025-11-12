using Microsoft.EntityFrameworkCore;

namespace FogadoWebAPI.Data
{
    public class FogadoDbContext : DbContext
    {
        public FogadoDbContext(DbContextOptions<FogadoDbContext> options) : base(options)
        {
        }
        public DbSet<FogadoWebAPI.Models.Foglalas> Foglalasok { get; set; }
        public DbSet<FogadoWebAPI.Models.Szoba> Szobak { get; set; }
        public DbSet<FogadoWebAPI.Models.Vendeg> Vendegek { get; set; }
    }
}
