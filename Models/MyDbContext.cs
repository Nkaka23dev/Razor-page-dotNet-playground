
using Microsoft.EntityFrameworkCore;

namespace razor_simple_app.Models;

public class MyDbContext : DbContext
{
    private readonly IConfiguration _configuration;
    public DbSet<Person> People { get; set; }

    public MyDbContext(DbContextOptions<MyDbContext> options, IConfiguration configuration)
    : base(options)
    {
        _configuration = configuration;
    }

    // protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    // {
    //     base.OnConfiguring(optionsBuilder);
    //     optionsBuilder.UseInMemoryDatabase("MyDB");
    // }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Person>()
        .Property(p => p.Id)
        .ValueGeneratedOnAdd();

        modelBuilder.Entity<Person>()
        .Property(p => p.Name)
        .HasMaxLength(100)
        .IsRequired();

        modelBuilder.Entity<Person>()
        .HasData(new Person { Id = 1, Name = "John Doe", Age = 30 }
);
    }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseNpgsql(_configuration.GetConnectionString("DefaultConnection"));
            // .EnableSensitiveDataLogging()
            // .LogTo(Console.WriteLine);
        }
    }
}
