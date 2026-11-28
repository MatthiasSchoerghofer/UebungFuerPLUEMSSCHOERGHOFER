using System.ComponentModel.DataAnnotations;

namespace Aufgabe1_ORMapping.Model;

public class Room
{
    public int Id { get;private  set; }
    [Required]
    public string Name { get; set; }
    [Required]
    public string Type { get; set; }

    public List<TrainingSession> TrainingSessions { get; set; } = new();
    

    public Room( string name, string type)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Type = type ?? throw new ArgumentNullException(nameof(type));
    }
}