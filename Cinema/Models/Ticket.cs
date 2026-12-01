using System;

namespace Cinema.Models
{
    public class Ticket
    {
        public string MovieName { get; set; }

        public DateTime SessionDateTime { get; set; }

        public string Hall { get; set; }

        public int Row { get; set; }

        public int SeatNumber { get; set; }

        public decimal Price { get; set; }
    }
}