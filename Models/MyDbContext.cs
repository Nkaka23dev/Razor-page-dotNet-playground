
using Microsoft.EntityFrameworkCore;

namespace razor_simple_app.Models;

public class MyDbContext : DbContext
{
    public DbSet<Person> People { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.UseInMemoryDatabase("MyDB");
    }
}
