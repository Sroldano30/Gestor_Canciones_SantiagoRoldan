using Gestor_Canciones_SantiagoRoldan.Models;
using Microsoft.EntityFrameworkCore;

namespace Gestor_Canciones_SantiagoRoldan.Data
{
    public class AppDBContext:DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {
        }
        public DbSet<Canciones> Canciones { get; set; }
    }
}
