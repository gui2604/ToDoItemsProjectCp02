using EfOracleCrud.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EfOracleCrud.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<TodoItem> TodoItems => Set<TodoItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Opcional, mas recomendado: definir schema default (nome do usuário Oracle em UPPERCASE)
        modelBuilder.HasDefaultSchema("EFCRUD");

        modelBuilder.Entity<Category>(e =>
        {
            e.ToTable("CATEGORIES");
            e.Property(p => p.Id).ValueGeneratedOnAdd();
            e.Property(p => p.Name).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<TodoItem>(e =>
        {
            e.ToTable("TODO_ITEMS");
            e.Property(p => p.Id).ValueGeneratedOnAdd();
            e.Property(p => p.Title).HasMaxLength(200).IsRequired();

            e.HasOne(t => t.Category)
             .WithMany(c => c.Todos)
             .HasForeignKey(t => t.CategoryId)
             .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
