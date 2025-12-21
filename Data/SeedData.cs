using System.Linq;
using TraSlöjd.Models;

namespace TraSlöjd.Data
{
    public static class SeedData
    {
        public static void Init(AppDbContext db)
        {
            if (db.Artworks.Any())
                return;

            db.Artworks.AddRange(
                new Artwork
                {
                    Id = 1,
                    Title = "Trästol Klassisk",
                    Description = "En klassisk stol i massivt trä.",
                    ImageUrl = "/images/placeholder.jpg",
                    Category = "Stolar",
                    Price = 100
                },
                new Artwork
                {
                    Id = 2,
                    Title = "Pall Rund",
                    Description = "Rund pall som passar i köket.",
                    ImageUrl = "/images/placeholder.jpg",
                    Category = "Stolar",
                    Price = 100
                },
                new Artwork
                {
                    Id = 3,
                    Title = "Bänk Stol",
                    Description = "Kombination av bänk och stol.",
                    ImageUrl = "/images/placeholder.jpg",
                    Category = "Stolar",
                    Price = 100
                },
                new Artwork
                {
                    Id = 4,
                    Title = "Fåtölj Mini",
                    Description = "Liten fåtölj med mjuka former.",
                    ImageUrl = "/images/placeholder.jpg",
                    Category = "Stolar",
                    Price = 100
                },
                new Artwork
                {
                    Id = 5,
                    Title = "Matbord Stor",
                    Description = "Stort matbord för hela familjen.",
                    ImageUrl = "/images/placeholder.jpg",
                    Category = "Bord",
                    Price = 100
                },
                new Artwork
                {
                    Id = 6,
                    Title = "Soffbord Låg",
                    Description = "Lågt soffbord i trä.",
                    ImageUrl = "/images/placeholder.jpg",
                    Category = "Bord",
                    Price = 100
                },
                new Artwork
                {
                    Id = 7,
                    Title = "Sidobord",
                    Description = "Litet sidobord till vardagsrummet.",
                    ImageUrl = "/images/placeholder.jpg",
                    Category = "Bord",
                    Price = 100
                },
                new Artwork
                {
                    Id = 8,
                    Title = "Arbetsbord",
                    Description = "Stabilt bord för arbete.",
                    ImageUrl = "/images/placeholder.jpg",
                    Category = "Bord",
                    Price = 100
                },

                new Artwork
                {
                    Id = 9,
                    Title = "Träfågel",
                    Description = "Liten skulptur formad som en fågel.",
                    ImageUrl = "/images/placeholder.jpg",
                    Category = "Skulpturer",
                    Price = 100
                },
                new Artwork
                {
                    Id = 10,
                    Title = "Abstrakt Form",
                    Description = "Abstrakt träskulptur.",
                    ImageUrl = "/images/placeholder.jpg",
                    Category = "Skulpturer",
                    Price = 100
                },
                new Artwork
                {
                    Id = 11,
                    Title = "Trärobot",
                    Description = "Robotfigur byggd av trä.",
                    ImageUrl = "/images/placeholder.jpg",
                    Category = "Skulpturer",
                    Price = 100
                },
                new Artwork
                {
                    Id = 12,
                    Title = "Mini Träd",
                    Description = "Skulptur som föreställer ett träd.",
                    ImageUrl = "/images/placeholder.jpg",
                    Category = "Skulpturer",
                    Price = 100
                },

                new Artwork
                {
                    Id = 13,
                    Title = "Träring",
                    Description = "Ring i trä med enkel design.",
                    ImageUrl = "/images/placeholder.jpg",
                    Category = "Smycken",
                    Price = 100
                },
                new Artwork
                {
                    Id = 14,
                    Title = "Halsband",
                    Description = "Halsband med trädetalj.",
                    ImageUrl = "/images/placeholder.jpg",
                    Category = "Smycken",
                    Price = 100
                },
                new Artwork
                {
                    Id = 15,
                    Title = "Armband",
                    Description = "Armband med träpärlor.",
                    ImageUrl = "/images/placeholder.jpg",
                    Category = "Smycken",
                    Price = 100
                },
                new Artwork
                {
                    Id = 16,
                    Title = "Brosch",
                    Description = "Brosch i form av ett löv.",
                    ImageUrl = "/images/placeholder.jpg",
                    Category = "Smycken",
                    Price = 100
                },
                new Artwork
                {
                    Id = 17,
                    Title = "Trätavla Sol",
                    Description = "Tavla med solmotiv i trä.",
                    ImageUrl = "/images/placeholder.jpg",
                    Category = "Tavlor",
                    Price = 100
                },
                new Artwork
                {
                    Id = 18,
                    Title = "Tavla Natur",
                    Description = "Naturmotiv i trä.",
                    ImageUrl = "/images/placeholder.jpg",
                    Category = "Tavlor",
                    Price = 100
                },
                new Artwork
                {
                    Id = 19,
                    Title = "Abstrakt Tavla",
                    Description = "Abstrakt trätavla.",
                    ImageUrl = "/images/placeholder.jpg",
                    Category = "Tavlor",
                    Price = 100
                },
                new Artwork
                {
                    Id = 20,
                    Title = "Tavla Berg",
                    Description = "Bergslandskap i trä.",
                    ImageUrl = "/images/placeholder.jpg",
                    Category = "Tavlor",
                    Price = 100
                }
            );

            db.SaveChanges();
        }
    }
}
