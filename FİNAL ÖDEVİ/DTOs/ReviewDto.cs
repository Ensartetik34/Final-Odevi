namespace FİNAL_ÖDEVİ.DTOs
{
    public class ReviewDto
    {
        public string Comment { get; set; } = "";
        public int Score { get; set; }
        public int GameId { get; set; }
        public int UserId { get; set; }
    }
}