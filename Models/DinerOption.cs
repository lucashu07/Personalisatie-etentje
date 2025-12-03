namespace Personalisatie_etentje.Models
{
    public class DinerOption
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string CuisineType { get; set; } = "";
        public DateTime Date { get; set; } = DateTime.Now;
        public TimeSpan Time { get; set; } = TimeSpan.Zero;
        public string Location { get; set; } = "";
        public decimal Price { get; set; } = 0m;

        public int NumberOfPeople { get; set; } = 1;

        public string Preferences { get; set; } = "Geen voorkeur";

        public string FullName { get; set; } = "";
        public string PhoneNumber { get; set;  } = "";

    }
}

