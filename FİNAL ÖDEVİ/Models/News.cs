namespace FİNAL_ÖDEVİ.Models
{
    public class News
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Content { get; set; } = "";
        public DateTime PublishDate { get; set; } = DateTime.Now;

        public int GameId { get; set; }
        public Game? Game { get; set; }
    }
}