
using IlokaLab3_API.Models;
using Microsoft.EntityFrameworkCore;

namespace IlokaLab3_API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Book>()
                .HasOne(b => b.Author)
                .WithMany(a => a.Books)
                .HasForeignKey(b => b.AuthorId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Author>().HasData(
                new Author { Id = 1, Name = "J.K. Rowling", Email = "jk@rowling.com", BirthDate = new DateTime(1965, 7, 31), Country = "UK" },
                new Author { Id = 2, Name = "George R.R. Martin", Email = "grrm@martin.com", BirthDate = new DateTime(1948, 9, 20), Country = "USA" },
                new Author { Id = 3, Name = "Stephen King", Email = "stephen@king.com", BirthDate = new DateTime(1947, 9, 21), Country = "USA" }
            );

            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "Harry Potter and the Sorcerer's Stone", Genre = "Fantasy", Pages = 309, Price = 19.99m, PublishedDate = new DateTime(1997, 6, 26), AuthorId = 1 },
                new Book { Id = 2, Title = "Harry Potter and the Chamber of Secrets", Genre = "Fantasy", Pages = 341, Price = 19.99m, PublishedDate = new DateTime(1998, 7, 2), AuthorId = 1 },
                new Book { Id = 3, Title = "A Game of Thrones", Genre = "Fantasy", Pages = 694, Price = 24.99m, PublishedDate = new DateTime(1996, 8, 6), AuthorId = 2 },
                new Book { Id = 4, Title = "The Shining", Genre = "Horror", Pages = 447, Price = 18.99m, PublishedDate = new DateTime(1977, 1, 28), AuthorId = 3 },
                new Book { Id = 5, Title = "It", Genre = "Horror", Pages = 1138, Price = 22.99m, PublishedDate = new DateTime(1986, 9, 15), AuthorId = 3 }
            );
        }
    }
}
