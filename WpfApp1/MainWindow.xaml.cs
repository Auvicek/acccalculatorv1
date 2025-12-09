using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using WpfApp1.Models;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using WpfApp1.Models;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        private readonly List<Car> _cars = new()
        {
            new Car { Name = "Aston Martin Vantage GT3", ConsumptionPerLap = 2.6 },
            new Car { Name = "Audi R8 LMS", ConsumptionPerLap = 2.7 },
            new Car { Name = "Bentley Continental GT3", ConsumptionPerLap = 2.9 },
            new Car { Name = "BMW M4 GT3", ConsumptionPerLap = 2.6 },
            new Car { Name = "BMW M6 GT3", ConsumptionPerLap = 2.8 },
            new Car { Name = "Ferrari 488 GT3 Evo", ConsumptionPerLap = 2.6 },
            new Car { Name = "Honda NSX GT3 Evo", ConsumptionPerLap = 2.5 },
            new Car { Name = "Lamborghini Huracan GT3 Evo", ConsumptionPerLap = 2.7 },
            new Car { Name = "McLaren 720S GT3", ConsumptionPerLap = 2.6 },
            new Car { Name = "Mercedes-AMG GT3", ConsumptionPerLap = 2.5 },
            new Car { Name = "Nissan GT-R NISMO GT3", ConsumptionPerLap = 2.8 },
            new Car { Name = "Porsche 911 GT3 R", ConsumptionPerLap = 2.4 },
            new Car { Name = "Audi R8 LMS Evo II", ConsumptionPerLap = 2.7 },
            new Car { Name = "Lexus RC F GT3", ConsumptionPerLap = 2.6 },
            new Car { Name = "Aston Martin V12 Vantage GT3 (DLC)", ConsumptionPerLap = 2.7 },
            new Car { Name = "McLaren 650S GT3 (DLC)", ConsumptionPerLap = 2.6 },
            new Car { Name = "Mercedes-AMG GT3 EVO (DLC)", ConsumptionPerLap = 2.5 },
            new Car { Name = "BMW M8 GTE (DLC)", ConsumptionPerLap = 2.9 },
            new Car { Name = "Porsche 911 RSR (DLC)", ConsumptionPerLap = 3.0 },
        };

        private readonly List<Track> _tracks = new()
        {
            new Track { Name = "Autodromo Nazionale Monza (GP)", LengthKm = 5.793 },
            new Track { Name = "Circuit de Spa-Francorchamps", LengthKm = 7.004 },
            new Track { Name = "Silverstone Circuit (GP)", LengthKm = 5.891 },
            new Track { Name = "Imola (Autodromo Enzo e Dino Ferrari)", LengthKm = 4.909 },
            new Track { Name = "Circuit de Barcelona-Catalunya", LengthKm = 4.655 },
            new Track { Name = "Mugello Circuit", LengthKm = 5.245 },
            new Track { Name = "Misano World Circuit Marco Simoncelli", LengthKm = 4.226 },
            new Track { Name = "Kyalami Grand Prix Circuit", LengthKm = 4.529 },
            new Track { Name = "Suzuka Circuit", LengthKm = 5.807 },
            new Track { Name = "Nürburgring GP", LengthKm = 5.148 },
            new Track { Name = "Brands Hatch (GP)", LengthKm = 3.916 },
            new Track { Name = "Zandvoort Circuit", LengthKm = 4.259 },
            new Track { Name = "Red Bull Ring", LengthKm = 4.318 },
            new Track { Name = "Paul Ricard (Le Castellet)", LengthKm = 5.842 },
            new Track { Name = "Laguna Seca (WeatherTech Raceway)", LengthKm = 3.602 },
            new Track { Name = "Donington Park (GP)", LengthKm = 4.023 },
            new Track { Name = "Monterey - Laguna Seca (short)", LengthKm = 3.602 },
            new Track { Name = "Portimao (Autódromo do Algarve)", LengthKm = 4.692 },
            new Track { Name = "Oulton Park (International)", LengthKm = 4.307 },
        };

        public MainWindow()
        {
            InitializeComponent();

            CarComboBox.ItemsSource = _cars;
            TrackComboBox.ItemsSource = _tracks;
            RoundingComboBox.SelectedIndex = 0;
            if (_cars.Count > 0) CarComboBox.SelectedIndex = 0;
            if (_tracks.Count > 0) TrackComboBox.SelectedIndex = 0;
        }

        private void CarComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CarComboBox.SelectedItem is Car car)
            {
                if (car.ConsumptionPerLap.HasValue)
                {
                    ConsumptionTextBox.Text = car.ConsumptionPerLap.Value.ToString("0.00", CultureInfo.CurrentCulture);
                    SetConsumptionUnit("lap");
                }
                else
                {
                    ConsumptionTextBox.Text = string.Empty;
                    SetConsumptionUnit("lap");
                }
            }
        }

        private void TrackComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TrackComboBox.SelectedItem is Track t)
            {
                TrackLengthTextBlock.Text = $"Délka tratě: {t.LengthKm:0.000} km";
            }
            else
            {
                TrackLengthTextBlock.Text = string.Empty;
            }
        }

        private void ReserveCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            ReserveValueTextBox.IsEnabled = true;
        }

        private void ReserveCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            ReserveValueTextBox.IsEnabled = false;
            ReserveValueTextBox.Text = string.Empty;
        }

        private void SetConsumptionUnit(string tag)
        {
            foreach (ComboBoxItem item in ConsumptionUnitComboBox.Items)
            {
                if ((item.Tag?.ToString() ?? "") == tag)
                {
                    item.IsSelected = true;
                    return;
                }
            }
        }

        private void EstimateFromTimeButton_Click(object sender, RoutedEventArgs e)
        {
            if (ConsumptionUnitComboBox.SelectedItem is ComboBoxItem unit && unit.Tag?.ToString() == "perkm")
            {
                if (TrackComboBox.SelectedItem is Track track)
                {
                    MessageBox.Show($"Pro trať {track.Name} ({track.LengthKm:0.000} km) lze přepočítat spotřebu: l/kolo = (l/km) * (délka tratě).", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Vyberte trať pro přepočet spotřeby z l/km na l/kolo.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            else
            {
                MessageBox.Show("Tato funkce je určena pro spotřebu zadanou v l/km.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        // Tolerantní parsování: akceptuje tečku i čárku a zkusí current/invariant culture
        private static bool TryParseDoubleFlexible(string input, out double result)
        {
            result = 0;
            if (string.IsNullOrWhiteSpace(input))
                return false;

            input = input.Trim();

            // 1) nejdříve current culture
            if (double.TryParse(input, NumberStyles.Float, CultureInfo.CurrentCulture, out result))
                return true;

            // 2) zkus invariant (uživatel mohl zadat tečku)
            if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
                return true;

            // 3) přepnout oddělovač (pokud current používá čárku, nahradíme tečky -> čárky, a naopak)
            var curDec = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
            var altDec = curDec == "," ? "." : ",";
            var normalized = input.Replace(altDec, curDec);

            return double.TryParse(normalized, NumberStyles.Float, CultureInfo.CurrentCulture, out result);
        }

        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            ResultTextBlock.Text = string.Empty;

            if (!TryParseDoubleFlexible(ConsumptionTextBox.Text, out var consumptionInput) || consumptionInput <= 0)
            {
                ResultTextBlock.Text = "Neplatná spotřeba. Zadejte kladné číslo (l/kolo nebo l/km).";
                return;
            }

            if (!int.TryParse(LapsTextBox.Text, NumberStyles.Integer, CultureInfo.CurrentCulture, out var laps) || laps <= 0)
            {
                ResultTextBlock.Text = "Neplatný počet kol. Zadejte celé kladné číslo.";
                return;
            }

            double consumptionPerLap;
            var unitTag = (ConsumptionUnitComboBox.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "lap";
            if (unitTag == "lap")
            {
                consumptionPerLap = consumptionInput;
            }
            else // perkm
            {
                if (!(TrackComboBox.SelectedItem is Track track) || track.LengthKm <= 0)
                {
                    ResultTextBlock.Text = "Pro přepočet z l/km na l/kolo musí být vybrána trať s platnou délkou.";
                    return;
                }

                consumptionPerLap = consumptionInput * track.LengthKm;
            }

            double baseFuel = consumptionPerLap * laps;

            double reserve = 0;
            if (ReserveCheckBox.IsChecked == true)
            {
                if (!TryParseDoubleFlexible(ReserveValueTextBox.Text, out var rvalue) || rvalue < 0)
                {
                    ResultTextBlock.Text = "Neplatná hodnota rezervy. Zadejte procento nebo litry >= 0.";
                    return;
                }

                if (ReservePercentRadio.IsChecked == true)
                {
                    reserve = baseFuel * (rvalue / 100.0);
                }
                else
                {
                    reserve = rvalue;
                }
            }

            double total = baseFuel + reserve;

            var sel = RoundingComboBox.SelectedItem as ComboBoxItem;
            if (sel != null && TryParseDoubleFlexible(sel.Tag?.ToString() ?? "0", out var rounding) && rounding > 0)
            {
                total = Math.Ceiling(total / rounding) * rounding;
            }

            var culture = CultureInfo.CurrentCulture;
            ResultTextBlock.Text =
                $"Spotřeba na kolo: {consumptionPerLap.ToString("0.000", culture)} l\n" +
                $"Základ: {baseFuel.ToString("0.00", culture)} l\n" +
                $"Rezerva: {reserve.ToString("0.00", culture)} l\n" +
                $"Požadováno celkem: {total.ToString("0.00", culture)} l";
        }
    }
}