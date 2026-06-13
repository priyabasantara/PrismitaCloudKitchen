using Microsoft.AspNetCore.Mvc;
using PrismitaCloudKitchen.Web.Models;

[ApiController]
[Route("api/[controller]")]
public class MenuController : ControllerBase
{
    private readonly PrismitaDbContext _context;

    public MenuController(PrismitaDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public ActionResult<IEnumerable<object>> GetMenu([FromQuery] string? category)
    {
        var query = _context.MenuItems.AsQueryable();
        
        if (!string.IsNullOrEmpty(category))
            query = query.Where(m => m.Category == category);

        var items = query.Select(m => new { m.Id, m.Name, m.Price, m.Category, m.Description }).ToList();
        return Ok(items);
    }

    [HttpGet("{id}")]
    public ActionResult<object> GetMenuItem(int id)
    {
        var item = _context.MenuItems.Find(id);
        if (item == null) return NotFound();
        return Ok(new { item.Id, item.Name, item.Price, item.Category, item.Description });
    }
}
