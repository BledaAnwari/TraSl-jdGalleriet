namespace TraSlöjd.Models
{
    public class Artwork
    {
        public int Id { get; set; }

        public string Title { get; set; } = "";

        public string Description { get; set; } = "";

        public int Price { get; set; }   

        public string ImageUrl { get; set; } = "";

        public string Category { get; set; } = ""; 
    }
}
