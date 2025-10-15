using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ModernApiProject.Domain.Entities
{
    public class Video
    {
        public string Title { get; set; }
        public int Year { get; set; }
        [Key]
        public string VideoID { get; set; }
        public string State { get; set; }
        public string Avalability { get; set; }
        public decimal DebyCost { get; set; }
        public decimal LostCost { get; set; }
        public string Address { get; set; }

        public virtual Location Location { get; set; }
        public virtual ICollection<Rent> Rents { get; set; } = new List<Rent>();
    }
}