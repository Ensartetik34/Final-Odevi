namespace FİNAL_ÖDEVİ.DTOs
{
    public class GameDto
    {
        public string Title { get; set; } = "";
        public int ReleaseYear { get; set; }
        public double Rating { get; set; }
        public int CategoryId { get; set; }
        public int PlatformId { get; set; }
        public int DeveloperId { get; set; }
        public int PublisherId { get; set; }
    }
}