namespace JobApi.Dto;

public class LeagueDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public List<TeamDto> TeamNames { get; set; } // Flattened or stripped of the 'League' property
}
public class TeamDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string TeamLeadName { get; set; }
    
}