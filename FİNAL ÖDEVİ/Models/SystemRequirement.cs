namespace FİNAL_ÖDEVİ.Models
{
    public class SystemRequirement
    {
        public int Id { get; set; }
        public string OS { get; set; } = "";
        public string Processor { get; set; } = "";
        public string RAM { get; set; } = "";
        public string GraphicsCard { get; set; } = "";

        public int GameId { get; set; }
        public Game? Game { get; set; }
    }
}