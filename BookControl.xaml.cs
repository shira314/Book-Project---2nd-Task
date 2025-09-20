using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace BookProjectShira
{
    public partial class BookControl : UserControl
    {
        public BookControl()
        {
            InitializeComponent();
            this.DataContext = this;
        }

        public static readonly DependencyProperty BookProperty =
            DependencyProperty.Register("Book", typeof(Book), typeof(BookControl), new PropertyMetadata(null));

        public Book Book
        {
            get => (Book)GetValue(BookProperty);
            set => SetValue(BookProperty, value);
        }

        public event EventHandler<BookEventArgs> BookHovered;

        private void UserControl_MouseEnter(object sender, MouseEventArgs e)
        {
            BookHovered?.Invoke(this, new BookEventArgs(Book));
        }
    }
}
