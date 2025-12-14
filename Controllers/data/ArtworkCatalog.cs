using System.Collections.Generic;
using TraSlöjdGalleriet.Models;

namespace TraSlöjdGalleriet.Data
{
    public static class ArtworkCatalog
    {
        private static readonly List<Artwork> _artworks = new()
        {
            new Artwork(
                id: 1,
                title: "Snurrig Pall 3000",
                description: "En pall som snurrar när du sätter dig, gjord av återvunnet trä.",
                price: 499,
                imageUrl: "/images/pall-snurrig.jpg",
                category: "Möbel"
            ),
            new Artwork(
                id: 2,
                title: "Krokig Skärbräda",
                description: "Skärbräda som är böjd i mitten, designad för att samla upp smulor.",
                price: 299,
                imageUrl: "/images/skarbrada-krokig.jpg",
                category: "Kök"
            ),
            new Artwork(
                id: 3,
                title: "Självsvängande Hylla",
                description: "Hylla som ser ut som den svänger, men sitter stabilt på väggen.",
                price: 899,
                imageUrl: "/images/hylla-svang.jpg",
                category: "Inredning"
            )
        };

        public static IReadOnlyList<Artwork> GetAll()
        {
            return _artworks;
        }

        public static Artwork? GetById(int id)
        {
            return _artworks.Find(a => a.Id == id);
        }
    }
}
