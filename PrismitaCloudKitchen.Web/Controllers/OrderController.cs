using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using PrismitaCloudKitchen.Web.Models;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrderController : ControllerBase
{
    private readonly PrismitaDbContext _context;

    public OrderController(PrismitaDbContext context)
    {
        _context = context;
    }

    private int GetUserId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

    [HttpPost]
    public async Task<ActionResult> CreateOrder([FromBody] CreateOrderRequest req)
    {
        var userId = GetUserId();
        var cartItems = _context.Carts.Where(c => c.UserId == userId).ToList();

        if (!cartItems.Any())
            return BadRequest("Cart is empty");

        var order = new Order
        {
            UserId = userId,
            DeliveryAddress = req.DeliveryAddress,
            CustomerPhone = req.Phone,
            Notes = req.Notes,
            Status = "pending",
            EstimatedDeliveryTime = DateTime.UtcNow.AddMinutes(30)
        };

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        decimal totalAmount = 0;
        foreach (var cartItem in cartItems)
        {
            var menuItem = _context.MenuItems.Find(cartItem.MenuItemId);
            if (menuItem != null)
            {
                var orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    MenuItemId = cartItem.MenuItemId,
                    Quantity = cartItem.Quantity,
                    Price = menuItem.Price,
                    Subtotal = cartItem.Quantity * menuItem.Price
                };
                _context.OrderItems.Add(orderItem);
                totalAmount += orderItem.Subtotal;
            }
        }

        order.TotalAmount = totalAmount;
        _context.Carts.RemoveRange(cartItems);
        await _context.SaveChangesAsync();

        return Ok(new { order = new { order.Id, order.Status, order.TotalAmount } });
    }

    [HttpGet("my-orders")]
    public ActionResult GetMyOrders()
    {
        var userId = GetUserId();
        var orders = _context.Orders
            .Where(o => o.UserId == userId)
            .Select(o => new
            {
                o.Id,
                o.Status,
                o.TotalAmount,
                CreatedAt = o.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"),
                Items = o.Items.Select(oi => new { oi.MenuItem!.Name, oi.Quantity }).ToList()
            })
            .ToList();

        return Ok(orders);
    }

    [HttpGet("{id}")]
    public ActionResult GetOrder(int id)
    {
        var userId = GetUserId();
        var order = _context.Orders
            .Where(o => o.Id == id && o.UserId == userId)
            .Select(o => new
            {
                o.Id,
                o.Status,
                o.TotalAmount,
                o.DeliveryAddress,
                o.CustomerPhone,
                CreatedAt = o.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"),
                EstimatedDeliveryTime = o.EstimatedDeliveryTime.ToString("yyyy-MM-dd HH:mm:ss"),
                items = o.Items.Select(oi => new
                {
                    oi.MenuItem!.Name,
                    oi.Quantity,
                    oi.Price,
                    oi.Subtotal
                }).ToList()
            })
            .FirstOrDefault();

        if (order == null) return NotFound();
        return Ok(order);
    }
}

public class CreateOrderRequest
{
    public string DeliveryAddress { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Notes { get; set; }
}
