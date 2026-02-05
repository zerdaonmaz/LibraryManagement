using LibraryManagement.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Persistence.Contexts
{
    public class LibraryDbContext : IdentityDbContext<ApplicationUser>
    {
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options)
            : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Loan> Loans { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Varsayılan kategoriler
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Roman", Description = "Kurgu ve edebiyat eserleri" },
                new Category { Id = 2, Name = "Bilim", Description = "Bilimsel ve teknik kitaplar" },
                new Category { Id = 3, Name = "Tarih", Description = "Tarih ve biyografi kitapları" },
                new Category { Id = 4, Name = "Çocuk", Description = "Çocuk ve gençlik kitapları" },
                new Category { Id = 5, Name = "Sanat", Description = "Sanat ve kültür kitapları" },
                new Category { Id = 6, Name = "Felsefe", Description = "Felsefe ve düşünce kitapları" }
            );
        }
    }
}

