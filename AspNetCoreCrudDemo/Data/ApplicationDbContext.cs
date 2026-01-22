using Microsoft.EntityFrameworkCore;
using AspNetCoreCrudDemo.Models;

namespace AspNetCoreCrudDemo.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<stud> Students { get; set; } = default!;


        // DbSet example
        // public DbSet<Student> Students { get; set; }
    }
}
