using Microsoft.EntityFrameworkCore;

namespace API.Models
{
    public class APIDbContext : DbContext
    {
        public APIDbContext(DbContextOptions<APIDbContext> options) : base(options)
        {

        }
        public DbSet<PaisModel> Paises { get; set; }

    }
}


