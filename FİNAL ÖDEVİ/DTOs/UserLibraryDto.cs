namespace FİNAL_ÖDEVİ.DTOs
{
    public class UserLibraryDto
    {
        public int PlayTimeHours { get; set; }
        public string Status { get; set; } = "Oynanıyor";
        public int UserId { get; set; }
        public int GameId { get; set; }
    }
}