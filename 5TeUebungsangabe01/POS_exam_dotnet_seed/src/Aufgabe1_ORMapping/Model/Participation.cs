using System.ComponentModel.DataAnnotations;

namespace Aufgabe1_ORMapping.Model;

public class Participation
{
    public int Id { get;private  set; }
    [Required]
    public TrainingSession TrainingSession { get; set; }

    [Required] 
    public Member Member { get; set; } = null!;

    public int? Rating { get; set; }


    private Participation() { }
    
    public Participation(int? rating,TrainingSession trainingSession, Member member)
    {
        Rating = rating;
        TrainingSession = trainingSession ?? throw new ArgumentNullException(nameof(trainingSession));
        Member = member ?? throw new ArgumentNullException(nameof(member));
    }
}