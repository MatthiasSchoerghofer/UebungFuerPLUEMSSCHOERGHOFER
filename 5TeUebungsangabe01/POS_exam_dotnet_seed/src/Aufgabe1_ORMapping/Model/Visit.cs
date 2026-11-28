using System.ComponentModel.DataAnnotations;

namespace Aufgabe1_ORMapping.Model;

public class Visit
{
    public int Id { get;private  set; }
    [Required]
    public DateTime Start { get; set; }
    public DateTime? End { get; set; }
    [Required]
    public Member Member { get; set; }


    private Visit() { }
    
    public Visit(DateTime start, DateTime? end, Member member)
    {
        Start = start;
        End = end;
        Member = member ?? throw new ArgumentNullException(nameof(member));
    }
}