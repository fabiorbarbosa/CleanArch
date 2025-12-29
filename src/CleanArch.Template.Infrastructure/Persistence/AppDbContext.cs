using CleanArch.Template.Domain.Todos;
using Microsoft.EntityFrameworkCore;

namespace CleanArch.Template.Infrastructure.Persistence;

internal sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<TodoItem> Todos => Set<TodoItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TodoItem>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Title).HasMaxLength(TodoItem.TitleMaxLength).IsRequired();
            b.Property(x => x.IsDone).IsRequired();
            b.Property(x => x.CreatedAt).IsRequired();
            b.Property(x => x.InactivatedAt);
        });
    }
}
