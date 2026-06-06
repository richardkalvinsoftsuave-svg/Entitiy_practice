namespace JobApi.Models;

public class Teams
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int LeagueId { get; set; }
    public virtual League? League { get; set; } 
}