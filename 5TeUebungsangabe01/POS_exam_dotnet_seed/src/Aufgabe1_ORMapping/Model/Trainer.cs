using System.ComponentModel.DataAnnotations;

namespace Aufgabe1_ORMapping.Model;

public class Trainer
{
    public int Id { get;private  set; }
    [Required]
    public string FirstName { get; set; }
    [Required]
    public string LastName { get; set; }
    [Required]
    public string Specialization { get; set; }
    [Required]
    public bool IsExternal { get; set; }
    public List<TrainingSession> Sessions { get; set; } = new();
    

    public Trainer(string firstName, string lastName, string specialization, bool isExternal)
    {

        FirstName = firstName ?? throw new ArgumentNullException(nameof(firstName));
        LastName = lastName ?? throw new ArgumentNullException(nameof(lastName));
        Specialization = specialization ?? throw new ArgumentNullException(nameof(specialization));
        IsExternal = isExternal;
    }
}