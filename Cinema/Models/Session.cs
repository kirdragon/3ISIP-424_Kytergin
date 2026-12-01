using System;
using System.Collections.Generic;

namespace Cinema.Models
{
    public class Session
    {
        public DateTime DateTime { get; set; }
        public string Hall { get; set; }
        public double HallRating { get; set; }
        public decimal Price { get; set; }

        public List<Seat> Seats { get; set; }
    }
}