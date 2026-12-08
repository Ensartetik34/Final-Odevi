namespace FİNAL_ÖDEVİ.Models
{
    public class Wishlist
    {
        public int Id { get; set; }
        public DateTime AddedDate { get; set; } = DateTime.Now;

        public int UserId { get; set; }
        public User? User { get; set; }

        public int GameId { get; set; }
        public Game? Game { get; set; }
    }
}