using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PrismitaCloudKitchen.Web.Models;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly PrismitaDbContext _context;

    public AdminController(PrismitaDbContext context)
    {
        _context = context;
    }

    [HttpGet("orders")]
    public ActionResult GetAllOrders()
    {
        var orders = _context.Orders
            .Select(o => new
            {
                o.Id,
                CustomerName = o.User!.Name,
                o.Status,
                o.TotalAmount,
                CreatedAt = o.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"),
                ItemCount = o.Items.Count()
            })
            .ToList();

        return Ok(orders);
    }

    [HttpPut("orders/{id}/status")]
    public async Task<ActionResult> UpdateOrderStatus(int id, [FromBody] UpdateStatusRequest req)
    {
        var order = _context.Orders.Find(id);
        if (order == null) return NotFound();

        order.Status = req.Status;
        order.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return Ok("Order status updated");
    }

    [HttpGet("customers")]
    public ActionResult GetCustomers()
    {
        var customers = _context.Users
            .Where(u => u.Role == "Customer")
            .Select(u => new
            {
                u.Id,
                u.Name,
                u.Email,
                u.Phone,
                OrderCount = u.Orders.Count(),
                TotalSpent = u.Orders.Sum(o => o.TotalAmount)
            })
            .ToList();

        return Ok(customers);
    }

    [HttpGet("dashboard")]
    public ActionResult GetDashboard()
    {
        return Ok(new
        {
            totalOrders = _context.Orders.Count(),
            totalCustomers = _context.Users.Count(u => u.Role == "Customer"),
            totalRevenue = _context.Orders.Sum(o => o.TotalAmount),
            pendingOrders = _context.Orders.Count(o => o.Status == "pending"),
            completedOrders = _context.Orders.Count(o => o.Status == "delivered")
        });
    }
}

public class UpdateStatusRequest
{
    public string Status { get; set; } = string.Empty;
}
