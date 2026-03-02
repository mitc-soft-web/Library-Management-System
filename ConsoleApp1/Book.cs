using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    public class Book
    {
        public Guid Id { get; } = Guid.NewGuid();
        public required string Title { get; set; }
        public required string Author { get; set; }
        public required int YearOfPublication { get; set; }
        public required AvailabilityStatus AvailabilityStatus { get; set; }


        
    }
}
