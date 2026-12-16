
using System;

namespace ReviewSystem.Models
{
    public class Review
    {
        public string GuestName { get; set; } = "";

        public DateTime VisitDate { get; set; }

        public string Category { get; set; } = "";

        public int Rating { get; set; }

        public string Comment { get; set; } = "";

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
