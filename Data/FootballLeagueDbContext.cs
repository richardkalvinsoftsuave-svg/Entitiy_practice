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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Teams>()
            .HasMany(m=> m.HomeMatches)
            .WithOne(m => m.HomeTeam)
            .HasForeignKey(m => m.HomeTeamId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Teams>()
            .HasMany(m=>  m.AwayMatches)
            .WithOne(m => m.AwayTeam)
            .HasForeignKey(m => m.AwayTeamId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Coach>().Property(p => p.Name).HasMaxLength(50);
      
        
    }
    
    public DbSet<Teams>  Teams { get; set; }
    public DbSet<League>  Leagues { get; set; }
    
    public DbSet<Match>  Matches { get; set; }
    
    public DbSet<Coach> Coaches { get; set; }
    
    
}