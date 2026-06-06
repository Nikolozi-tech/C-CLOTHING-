using Microsoft.AspNetCore.Mvc;
using System.Linq;

public class ShopController : Controller
{
    private ApplicationDbContext _db;

    public ShopController(ApplicationDbContext db)
    {
        _db = db;
    }

    public IActionResult Index()
    {
        var p = _db.Products.ToList();
        return View(p);
    }
}
