using EFCore_Part1.Model;
using Microsoft.EntityFrameworkCore;

namespace EFCore_Part1
{
    public class AppDBContext :DbContext
    {

        public AppDBContext(DbContextOptions<AppDBContext> dbContext) : base(dbContext){ }

        public DbSet<Author> Author { get; set; }
        public DbSet<Book> Books { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            
            modelBuilder.Entity<Author>()
                .HasMany(s => s.books)
                .WithMany(a => a.Authors);

            
        }
    }
}
