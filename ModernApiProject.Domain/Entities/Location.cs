using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ModernApiProject.Domain.Entities
{
    public class Location
    {
        [Key]
        public string Address { get; set; }

        public virtual ICollection<Book> Books { get; set; } = new List<Book>();
        public virtual ICollection<Video> Videos { get; set; } = new List<Video>();
    }
}