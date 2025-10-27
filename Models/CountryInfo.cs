namespace Blazor.Models
{
    public class CountryInfo
    {

        public string Country { get; set; }

        public string Continent { get; set; }

        public int PopulationInMillions { get; set; }

        public CountryInfo(string country, string continent, int populationInMillions)
        {
            Country = country;
            Continent = continent;
            PopulationInMillions = populationInMillions;
        }

        public static List<CountryInfo> GetCountries()
        {
            return new List<CountryInfo>
            {
                new CountryInfo("Canada", "North America", 38),
                new CountryInfo("Canaaa", "North America", 38),
                new CountryInfo("Canabbb", "North America", 38),
                new CountryInfo("Canzzzz", "North America", 38),
                new CountryInfo("Brazil", "South America", 212),
                new CountryInfo("France", "Europe", 67),
                new CountryInfo("Japan", "Asia", 125),
                new CountryInfo("Nigeria", "Africa", 206),
                new CountryInfo("Australia", "Oceania", 26),
                new CountryInfo("Egypt", "Africa", 104),
                new CountryInfo("Mexico", "North America", 128),
                new CountryInfo("United States", "North America", 331),
                new CountryInfo("China", "Asia", 1410),
                new CountryInfo("India", "Asia", 1380),
                new CountryInfo("Germany", "Europe", 83),
                new CountryInfo("United Kingdom", "Europe", 67),
                new CountryInfo("Italy", "Europe", 60),
                new CountryInfo("Spain", "Europe", 47),
                new CountryInfo("Argentina", "South America", 45),
                new CountryInfo("Colombia", "South America", 51),
                new CountryInfo("Chile", "South America", 19),
                new CountryInfo("Peru", "South America", 33),
                new CountryInfo("Venezuela", "South America", 28),
                new CountryInfo("South Africa", "Africa", 60),
                new CountryInfo("Kenya", "Africa", 54),
                new CountryInfo("Ghana", "Africa", 32),
                new CountryInfo("Morocco", "Africa", 37),
                new CountryInfo("Ethiopia", "Africa", 120),
                new CountryInfo("South Korea", "Asia", 52),
                new CountryInfo("North Korea", "Asia", 26),
                new CountryInfo("Indonesia", "Asia", 276),
                new CountryInfo("Vietnam", "Asia", 98),
                new CountryInfo("Thailand", "Asia", 70),
                new CountryInfo("Philippines", "Asia", 113),
                new CountryInfo("Singapore", "Asia", 6),
                new CountryInfo("Malaysia", "Asia", 33),
                new CountryInfo("Norway", "Europe", 5),
                new CountryInfo("Sweden", "Europe", 10),
                new CountryInfo("Finland", "Europe", 5),
                new CountryInfo("Denmark", "Europe", 6),
                new CountryInfo("Poland", "Europe", 38),
                new CountryInfo("Portugal", "Europe", 10),
                new CountryInfo("Netherlands", "Europe", 17),
                new CountryInfo("Switzerland", "Europe", 9),
                new CountryInfo("Austria", "Europe", 9),
                new CountryInfo("Ireland", "Europe", 5),
                new CountryInfo("Costa Rica", "North America", 5),
                new CountryInfo("Cuba", "North America", 11),
                new CountryInfo("Panama", "North America", 4),
                new CountryInfo("Jamaica", "North America", 3),
                new CountryInfo("Dominican Republic", "North America", 11),
                new CountryInfo("New Zealand", "Oceania", 5),
                new CountryInfo("Fiji", "Oceania", 1),
                new CountryInfo("Papua New Guinea", "Oceania", 9),
                new CountryInfo("Turkey", "Asia/Europe", 85),
                new CountryInfo("Iran", "Asia", 85),
                new CountryInfo("Iraq", "Asia", 43),
                new CountryInfo("Israel", "Asia", 9),
                new CountryInfo("Saudi Arabia", "Asia", 36),
                new CountryInfo("Qatar", "Asia", 3),
                new CountryInfo("United Arab Emirates", "Asia", 10),
                new CountryInfo("Pakistan", "Asia", 240),
                new CountryInfo("Bangladesh", "Asia", 170)
            };

        }
    }
}
