namespace FİNAL_ÖDEVİ.Models
{
    public class DLC
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public int ReleaseYear { get; set; }

        public int GameId { get; set; }
        public Game? Game { get; set; }
    }
}