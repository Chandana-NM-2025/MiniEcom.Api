using System.Text.Json.Serialization;

namespace MiniEcom.Api.Models
{
    public class Product
    {
        public int ProductID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        [JsonIgnore]
        public List<Cart>? Carts { get; set; }
        [JsonIgnore]
        public List<OrderDetail>? OrderDetails { get; set; }
    }

}
