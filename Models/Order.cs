namespace ToyShop.Models
{
    public class Order
    {
        public int Id { get; set; }
        
        public int ClientId { get; set; }
        public Client Client { get; set; }

        public int ToyId { get; set; }
        public Toy Toy { get; set; }

        public int Quantity { get; set; }
        public string Status { get; set; } = "В ожидании сборки";
    }
}
