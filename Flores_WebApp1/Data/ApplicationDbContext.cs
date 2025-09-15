using Microsoft.EntityFrameworkCore;
using Flores_WebApp1.Models;

namespace Flores_WebApp1.Data
{
    public class ApplicationDbContext : DbContext
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Student> Students { get; set; }
    }
}


