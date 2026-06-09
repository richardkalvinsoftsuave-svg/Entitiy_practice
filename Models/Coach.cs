namespace JobApi.Models;

public class Coach
{
    public int Id { get; set; }
    public required String Name { get; set; }
    public int? TeamId { get; set; }
    public virtual Teams Team { get; set; }
}