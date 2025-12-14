namespace TraSlöjdGalleriet.Models
{
    public class Artwork
    {
        public int Id { get; set; }              // unikt id
        public string Title { get; set; }        // namn på alstret
        public string Description { get; set; }  // kort beskrivning
        public decimal Price { get; set; }       // ev. pris
        public string ImageUrl { get; set; }     // länk till bild (kan vara tom)
        public string Category { get; set; }     // typ: "Stol", "Hylla", "Annat"

        public Artwork(int id, string title, string description,
                       decimal price, string imageUrl, string category)
        {
            Id = id;
            Title = title;
            Description = description;
            Price = price;
            ImageUrl = imageUrl;
            Category = category;
        }
    }
}
