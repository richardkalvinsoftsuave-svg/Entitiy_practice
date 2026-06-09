namespace JobApi.Models;

public class Match
{
    public int Id { get; set; }
    public int HomeTeamId { get; set; }
    public virtual Teams HomeTeam { get; set; }
    public int AwayTeamId { get; set; }
    public virtual Teams AwayTeam { get; set; }
    public DateTime StartDate { get; set; }
}