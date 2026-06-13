namespace PrismitaCloudKitchen.Web.Models;

public class Cart
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int MenuItemId { get; set; }
    public int Quantity { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User? User { get; set; }
    public MenuItem? MenuItem { get; set; }
}
