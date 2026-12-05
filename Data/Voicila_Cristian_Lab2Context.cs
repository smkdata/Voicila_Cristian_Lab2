using Microsoft.EntityFrameworkCore;
using Voicila_Cristian_Lab2.Models;

namespace Voicila_Cristian_Lab2.Data;
public class Voicila_Cristian_Lab2Context(DbContextOptions<Voicila_Cristian_Lab2Context> options) : DbContext(options)
{
    public DbSet<Book> Book => Set<Book>();
    public DbSet<Publisher> Publisher => Set<Publisher>();

    public DbSet<Authors> Authors => Set<Authors>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>().HasOne(book => book.Author).WithMany(author => author.Books)
            .HasForeignKey(book => book.AuthorID).OnDelete(DeleteBehavior.SetNull);
        modelBuilder.Entity<Book>().HasOne(book => book.Publisher).WithMany(publisher => publisher.Books)
            .HasForeignKey(book => book.PublisherID).OnDelete(DeleteBehavior.SetNull);
    }
}
