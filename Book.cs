using System;

namespace BookProjectShira
{
    public class Book
    {
        public string Name { get; set; }
        public string Language { get; set; }
        public int NumberOfPages { get; set; }
        public string ImagePath { get; set; }
        public DateTime DateBorrowed { get; set; }
        public DateTime? ReturnDate { get; set; }

        public bool IsBorrowed => !ReturnDate.HasValue;

        public int DaysSinceBorrowed => IsBorrowed
            ? (DateTime.Now - DateBorrowed).Days
            : 0;
    }
}
