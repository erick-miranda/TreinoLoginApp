using Microsoft.EntityFrameworkCore;
using TreinoLoginApp.API.Models;

namespace TreinoLoginApp.API.Data
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions options) : base(options)
        {

        }

        public DbSet<UsuarioModel> Usuarios => Set<UsuarioModel>();
    }
}
