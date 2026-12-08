namespace FİNAL_ÖDEVİ.Models
{
    public class Game
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public int ReleaseYear { get; set; }
        public double Rating { get; set; }

        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public int PlatformId { get; set; }
        public Platform? Platform { get; set; }

        public int DeveloperId { get; set; }
        public Developer? Developer { get; set; }

        public int PublisherId { get; set; }
        public Publisher? Publisher { get; set; }
    }
}
