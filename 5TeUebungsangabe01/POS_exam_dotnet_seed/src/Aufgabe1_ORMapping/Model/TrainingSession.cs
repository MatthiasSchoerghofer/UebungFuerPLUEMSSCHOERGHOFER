using System.ComponentModel.DataAnnotations;

namespace Aufgabe1_ORMapping.Model;

public class TrainingSession
{
    public int Id { get;private  set; }
    [Required]
    public DateTime Time { get; set; }
    [Required] 
    public string Type { get; set; }
    [Required]
    public int DurationMinutes { get; set; }
    [Required]
    public int MaxParticipants { get; set; }
    [Required]
    public Room Room { get; set; }
    [Required]
    public Trainer Trainer { get; set; }

    public List<Participation> Participations { get; set; } = new();
    

    private TrainingSession() { }
    
    public TrainingSession(DateTime time, string type, int durationMinutes, int maxParticipants, Room room,
        Trainer trainer)
    {
        Time = time;
        Type = type ?? throw new ArgumentNullException(nameof(type));
        DurationMinutes = durationMinutes;
        MaxParticipants = maxParticipants;
        Room = room ?? throw new ArgumentNullException(nameof(room));
        Trainer = trainer ?? throw new ArgumentNullException(nameof(trainer));
    }
}