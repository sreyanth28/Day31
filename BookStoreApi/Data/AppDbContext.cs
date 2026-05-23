using BookStoreApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace BookStoreApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Book> Books => Set<Book>();
    public DbSet<Author> Authors => Set<Author>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed Seed Data
        modelBuilder.Entity<Author>().HasData(
            new Author { Id = 1, Name = "J.K. Rowling" },
            new Author { Id = 2, Name = "George R.R. Martin" }
        );

        modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, Title = "Harry Potter and the Sorcerer's Stone", AuthorId = 1, PublicationYear = 1997 },
            new Book { Id = 2, Title = "A Game of Thrones", AuthorId = 2, PublicationYear = 1996 }
        );
    }
}