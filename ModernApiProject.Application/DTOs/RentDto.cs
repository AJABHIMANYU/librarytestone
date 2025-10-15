namespace ModernApiProject.Application.DTOs
{
    public class RentDto
    {
        public int RentID { get; set; }
        public int CardID { get; set; }
        public string BookID { get; set; }
        public string VideoID { get; set; }
        public DateTime AppropriationDate { get; set; }
        public DateTime ReturnDate { get; set; }
    }
}