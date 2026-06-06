using JobApi.Models;
using Microsoft.EntityFrameworkCore;

namespace JobApi.Data;

public class FootballLeagueDbContext :DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            "Server=.\\SQLEXPRESS;Database=footballDb;Trusted_Connection=True;TrustServerCertificate=True;");
    }
    public DbSet<Teams>  Teams { get; set; }
    public DbSet<League>  Leagues { get; set; }
}