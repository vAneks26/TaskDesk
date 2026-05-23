using Microsoft.EntityFrameworkCore;
using TaskDesk.Models;

namespace TaskDesk.Data;

public class AppDbContext : DbContext
{
    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=taskdesk.db");
    }
}