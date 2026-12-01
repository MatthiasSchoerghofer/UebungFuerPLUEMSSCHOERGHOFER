using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Aufgabe1_ORMapping.Model;

[Owned]
public record Address(
    [property: Required] string Street,
    [property: Required] string ZipCode,
    [property: Required] string City);
