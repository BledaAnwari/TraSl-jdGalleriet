using Microsoft.AspNetCore.Mvc;
using TraSlöjdGalleriet.Data;

namespace TraSlöjdGalleriet.Controllers
{
    public class GalleryController : Controller
    {
        // /Gallery eller /Gallery/Index
        public IActionResult Index()
        {
            var artworks = ArtworkCatalog.GetAll();
            return View(artworks);
        }

        // Extra (frivilligt): detaljer-sida för ett alster
        public IActionResult Details(int id)
        {
            var artwork = ArtworkCatalog.GetById(id);
            if (artwork == null)
            {
                return NotFound();
            }

            return View(artwork);
        }
    }
}
