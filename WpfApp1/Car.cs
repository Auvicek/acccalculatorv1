
using System;

namespace WpfApp1.Models
{
    public class Car
    {
        public string Name { get; set; } = string.Empty;

        // Primární údaje: spotřeba v litrech na kolo (l / kolo)
        public double? ConsumptionPerLap { get; set; }

        // Alternativa: spotřeba v litrech na 100 km (ponecháno pro případ importu, nepoužívá se v UI)
        public double? ConsumptionPer100Km { get; set; }

        public override string ToString()
        {
            // Zobrazit pouze název auta (uživatel zadává spotřebu ručně)
            return Name;
        }
    }
}