using System.Text.Json.Serialization;

namespace MiniEcom.Api.Models
{
    public class Order
    {
        public int OrderID { get; set; }
        public int UserID { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Pending";

        [JsonIgnore]
        public User? User { get; set; }
        [JsonIgnore]
        public List<OrderDetail>? OrderDetails { get; set; }
    }

}
