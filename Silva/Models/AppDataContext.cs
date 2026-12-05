using Microsoft.EntityFrameworkCore;

namespace Silva.Models;

public class AppDataContext : DbContext
{
    public DbSet<Folha> Folhas { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=Joao_Silva.db");
    }
}