using System;

namespace WpfApp1.Models
{
    public class Track
    {
        public string Name { get; set; } = string.Empty;

        // Délka okruhu v kilometrech
        public double LengthKm { get; set; }

        public override string ToString() => $"{Name} ({LengthKm:0.000} km)";
    }
}