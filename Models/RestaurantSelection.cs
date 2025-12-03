namespace Personalisatie_etentje.Models
{
    public class RestaurantSelection
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Category { get; set; } = "";
        public decimal Price { get; set; }
    }
}
