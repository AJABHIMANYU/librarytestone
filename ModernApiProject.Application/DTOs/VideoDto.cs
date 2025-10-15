namespace ModernApiProject.Application.DTOs
{
    public class VideoDto
    {
        public string Title { get; set; }
        public int Year { get; set; }
        public string VideoID { get; set; }
        public string State { get; set; }
        public string Avalability { get; set; }
        public decimal DebyCost { get; set; }
        public decimal LostCost { get; set; }
        public string Address { get; set; }
    }
}