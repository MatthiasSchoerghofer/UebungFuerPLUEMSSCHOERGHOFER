using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Aufgabe1_ORMapping.Model;

[Owned]
public record Inspection(
    DateTime InspectionDate,
    bool Passed = true,
    string? InspectorNote = null)
{
    [Key]
    public int Id { get; private set; }
}
