using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;

namespace Aufgabe1_ORMapping.Model;

    [Owned]
    public record Vin
    {
        public string Value { get; }

        public Vin(string value)
        {
            if (string.IsNullOrWhiteSpace(value) ||
                !Regex.IsMatch(value, @"\A[A-HJ-NPR-Z0-9]{17}\z"))
            {
                throw new ArgumentException("Invalid VIN");
            }

            Value = value;
        }
    }