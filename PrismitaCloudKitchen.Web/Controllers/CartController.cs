using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using PrismitaCloudKitchen.Web.Models;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CartController : ControllerBase
{
    private readonly PrismitaDbContext _context;

    public CartController(PrismitaDbContext context)
    {
        _context = context;
    }

    private int GetUserId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

    [HttpGet]
    public ActionResult GetCart()
    {
        var userId = GetUserId();
        var cartItems = _context.Carts
            .Where(c => c.UserId == userId)
            .Join(_context.MenuItems, c => c.MenuItemId, m => m.Id, (c, m) => new
            {
                itemId = c.MenuItemId,
                m.Name,
                m.Price,
                c.Quantity,
                subtotal = c.Quantity * m.Price
            })
            .ToList();

        return Ok(new
        {
            items = cartItems,
            totalPrice = cartItems.Sum(i => i.subtotal)
        });
    }

    [HttpPost("add")]
    public async Task<ActionResult> AddToCart([FromBody] CartAddRequest req)
    {
        var userId = GetUserId();
        var existing = _context.Carts.FirstOrDefault(c => c.UserId == userId && c.MenuItemId == req.MenuItemId);

        if (existing != null)
        {
            existing.Quantity += req.Quantity;
        }
        else
        {
            _context.Carts.Add(new Cart { UserId = userId, MenuItemId = req.MenuItemId, Quantity = req.Quantity });
        }

        await _context.SaveChangesAsync();
        return Ok("Item added to cart");
    }

    [HttpPost("remove")]
    public async Task<ActionResult> RemoveFromCart([FromBody] CartRemoveRequest req)
    {
        var userId = GetUserId();
        var cartItem = _context.Carts.FirstOrDefault(c => c.UserId == userId && c.MenuItemId == req.MenuItemId);

        if (cartItem != null)
        {
            _context.Carts.Remove(cartItem);
            await _context.SaveChangesAsync();
        }

        return Ok("Item removed");
    }
}

public class CartAddRequest
{
    public int MenuItemId { get; set; }
    public int Quantity { get; set; }
}

public class CartRemoveRequest
{
    public int MenuItemId { get; set; }
}
