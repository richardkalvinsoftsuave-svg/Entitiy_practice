namespace JobApi.Models;
using System.Text.Json.Serialization;

public class Person
{
    [JsonIgnore]
    public int Id { get; set; }
    public  string? Name { get; set; } 
    
    public int Age { get; set; }
}