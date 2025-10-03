using System.Text.Json.Serialization;
using MiniEcom.Api.Models;

public class User
{
    public int UserID { get; set; }
    public string Username { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
    public string Role { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Make navigation properties nullable and ignore in JSON
    [JsonIgnore]
    public List<Cart>? Carts { get; set; }

    [JsonIgnore]
    public List<Order>? Orders { get; set; }
}
