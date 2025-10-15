using System;
using System.ComponentModel.DataAnnotations;

namespace ModernApiProject.Domain.Entities
{
    public class Rent
    {
        [Key]
        public int RentID { get; set; }
        public int CardID { get; set; }
        public string BookID { get; set; }
        public string VideoID { get; set; }
        public DateTime AppropriationDate { get; set; }
        public DateTime ReturnDate { get; set; }

        public virtual Card Card { get; set; }
        public virtual Book Book { get; set; }
        public virtual Video Video { get; set; }
    }
}