using System;
using System.Globalization;

namespace Lab06_2
{
    public class Town
    {
        public string Name { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public int Population { get; set; }
        public double YearIncome { get; set; }
        public double Square { get; set; }
        public bool HasPort { get; set; }
        public bool HasAirport { get; set; }

        public double GetYearIncomePerInhabitant()
        {
            return Population > 0 ? YearIncome / Population : 0;
        }

        public string ToDisplayString()
        {
            return string.Format(
                "{0}, {1}, {2}. Мешканців: {3}. Річний дохід: {4:0.00} грн. " +
                "Площа: {5:0.000} кв. км. [{6} | {7}] | " +
                "Річний дохід на мешканця: {8:0.00} грн",
                Name, Country, Region, Population, YearIncome, Square,
                HasPort ? "Є порт" : "Немає порта",
                HasAirport ? "Є аеропорт" : "Немає аеропорта",
                GetYearIncomePerInhabitant());
        }

        public string ToFileLine()
        {
            return string.Join(";",
                Name.Replace(";", ","),
                Country.Replace(";", ","),
                Region.Replace(";", ","),
                Population.ToString(CultureInfo.InvariantCulture),
                YearIncome.ToString(CultureInfo.InvariantCulture),
                Square.ToString(CultureInfo.InvariantCulture),
                HasPort,
                HasAirport);
        }

        public static Town FromFileLine(string line)
        {
            string[] parts = line.Split(';');
            if (parts.Length < 8)
                throw new FormatException("Невірний формат рядка у файлі.");

            return new Town
            {
                Name = parts[0],
                Country = parts[1],
                Region = parts[2],
                Population = int.Parse(parts[3], CultureInfo.InvariantCulture),
                YearIncome = double.Parse(parts[4], CultureInfo.InvariantCulture),
                Square = double.Parse(parts[5], CultureInfo.InvariantCulture),
                HasPort = bool.Parse(parts[6]),
                HasAirport = bool.Parse(parts[7])
            };
        }
    }
}