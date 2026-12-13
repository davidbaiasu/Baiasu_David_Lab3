using Microsoft.EntityFrameworkCore;

public class Baiasu_David_Lab3Context(DbContextOptions<Baiasu_David_Lab3Context> options) : DbContext(options)
{
    public DbSet<Baiasu_David_Lab3.Models.Book> Book { get; set; } = default!;
    public DbSet<Baiasu_David_Lab3.Models.Publisher> Publisher { get; set; } = default!;
    public DbSet<Baiasu_David_Lab3.Models.Author> Author { get; set; } = default!;

}
