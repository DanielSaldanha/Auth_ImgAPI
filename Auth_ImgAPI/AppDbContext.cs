using Auth_ImgAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace Auth_ImgAPI
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<User> GenericPerfil { get; set; }
    }
}
