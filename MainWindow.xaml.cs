using System;
using System.Collections.Generic;
using System.Windows;

namespace BookProjectShira
{
    public partial class MainWindow : Window
    {
        public List<Book> Books { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            LoadBooks();
            DisplayBooks();
        }

        private void LoadBooks()
        {
            Books = new List<Book>
            {
                new Book { Name = "The Hobbit", Language = "English", NumberOfPages = 310, ImagePath = "Images/thehobbit.jpg", DateBorrowed = DateTime.Now.AddDays(-4), ReturnDate = null },
                new Book { Name = "Le Petit Prince", Language = "French", NumberOfPages = 96, ImagePath = "Images/lepetitprince.jpg", DateBorrowed = DateTime.Now.AddDays(-10), ReturnDate = DateTime.Now.AddDays(-2) },
                new Book { Name = "Don Quixote", Language = "Spanish", NumberOfPages = 863, ImagePath = "Images/donquixote.jpg", DateBorrowed = DateTime.Now.AddDays(-7), ReturnDate = null },
                new Book { Name = "Faust", Language = "German", NumberOfPages = 200, ImagePath = "Images/faust.jpg", DateBorrowed = DateTime.Now.AddDays(-20), ReturnDate = new DateTime(2025, 8, 27) },
                new Book { Name = "Inferno", Language = "Italian", NumberOfPages = 300, ImagePath = "Images/inferno.jpg", DateBorrowed = DateTime.Now.AddDays(-1), ReturnDate = new DateTime(2025, 9, 3) },
            };
        }

        private void DisplayBooks()
        {
            foreach (var book in Books)
            {
                var bookControl = new BookControl
                {
                    Book = book
                };

                bookControl.BookHovered += BookControl_BookHovered;

                BooksPanel.Children.Add(bookControl);
            }
        }

        private void BookControl_BookHovered(object sender, BookEventArgs e)
        {
            if (e.Book.IsBorrowed)
            {
                MessageBox.Show($"'{e.Book.Name}' is currently borrowed.\nDays since borrowed: {e.Book.DaysSinceBorrowed}", "Book Borrowed", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show($"'{e.Book.Name}' has been returned.", "Book Returned", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}
