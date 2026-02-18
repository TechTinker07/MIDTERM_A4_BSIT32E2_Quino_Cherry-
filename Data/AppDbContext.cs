using Microsoft.EntityFrameworkCore;

namespace RandomQuoteApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Quote> Quotes => Set<Quote>();
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Seed initial data
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "funny" },
            new Category { Id = 2, Name = "sweet" },
            new Category { Id = 3, Name = "dark" },
            new Category { Id = 4, Name = "sarcastic" }
        );

        modelBuilder.Entity<Quote>().HasData(
            new Quote { Id = 1, Text = "Code is like humor. When you have to explain it, it's bad.", Author = "Cory House", CategoryId = 1 }
        );
    }
}