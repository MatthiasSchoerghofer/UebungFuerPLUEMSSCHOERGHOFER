using System.ComponentModel.DataAnnotations;

namespace Aufgabe1_ORMapping.Model;

public class Member
{
     public int Id { get;private  set; }
     [Required]
     public string FirstName { get; set; }
     [Required]
     public string LastName { get; set; }
     [Required]
     public string Email { get; set; }
     [Required]
     public string MembershipType { get; set; }
     [Required]
     public DateTime ActiveSince { get; set; }
     [Required]
     public bool IsActive { get; set; }

     public List<Visit>  Visits { get; set; } = new();

     public List<Participation> Participations { get; set; } = new();


     public Member(string firstName, string lastName, string email, string membershipType, DateTime activeSince,
          bool isActive)
     {
          FirstName = firstName ?? throw new ArgumentNullException(nameof(firstName));
          LastName = lastName ?? throw new ArgumentNullException(nameof(lastName));
          Email = email ?? throw new ArgumentNullException(nameof(email));
          MembershipType = membershipType ?? throw new ArgumentNullException(nameof(membershipType));
          ActiveSince = activeSince;
          IsActive = isActive;
     }
     
     
}