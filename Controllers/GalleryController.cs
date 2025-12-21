using Microsoft.AspNetCore.Mvc;
using System.Linq;
using TraSlöjd.Data;

namespace TraSlöjd.Controllers
{
    public class GalleryController : Controller
    {
        private readonly AppDbContext _db;

        public GalleryController(AppDbContext db)
        {
            _db = db;
        }

        // /Gallery (Alla alster)
        public IActionResult Index()
        {
            var artworks = _db.Artworks.ToList();
            ViewData["Category"] = "Alla";
            return View(artworks);
        }

        // /Gallery/Category/Stolar
        public IActionResult Category(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
                return RedirectToAction(nameof(Index));

            var artworks = _db.Artworks
                .Where(a => a.Category == category)
                .ToList();

            ViewData["Category"] = category;
            return View("Index", artworks);
        }

        // /Gallery/Details/1
        public IActionResult Details(int id)
        {
            var artwork = _db.Artworks.FirstOrDefault(a => a.Id == id);

            if (artwork is null)
                return NotFound();

            return View(artwork);
        }
    }
}
