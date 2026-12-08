namespace FİNAL_ÖDEVİ.Models
{
    public class Review
    {
        public int Id { get; set; }
        public string Comment { get; set; } = "";
        public int Score { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public int GameId { get; set; }
        public Game? Game { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }
    }
}