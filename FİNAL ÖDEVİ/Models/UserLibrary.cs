namespace FİNAL_ÖDEVİ.Models
{
    public class UserLibrary
    {
        public int Id { get; set; }
        public int PlayTimeHours { get; set; }
        public string Status { get; set; } = "Oynanıyor";

        public int UserId { get; set; }
        public User? User { get; set; }

        public int GameId { get; set; }
        public Game? Game { get; set; }
    }
}