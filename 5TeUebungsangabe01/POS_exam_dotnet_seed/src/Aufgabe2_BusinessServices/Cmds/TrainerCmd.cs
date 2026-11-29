using System.ComponentModel.DataAnnotations;

namespace Aufgabe2_BusinessServices.Cmds;

public class TrainerCmd
{
    [Required]
    public string FirstName { get; set; }
    [Required]
    public string LastName { get; set; }
    [Required]
    public string Specialization { get; set; }
    [Required]
    public bool IsExternal { get; set; }
}