namespace lab8
{
    public partial class MainPage : ContentPage
    {
        List<Book> Books = new List<Book>();

        public MainPage()
        {
            InitializeComponent();

            Books.Add(new Book
            {
                Title = "Book1",
                Price = "50",
                ImageUrl = "book1.jpg"
            });
            Books.Add(new Book
            {
                Title = "Book2",
                Price = "150",
                ImageUrl = "book2.jpg"
            });
            Books.Add(new Book
            {
                Title = "Book3",
                Price = "250",
                ImageUrl = "book3.png"
            });
            Books.Add(new Book
            {
                Title = "Book4",
                Price = "240",
                ImageUrl = "book4.jpg"
            });
            myListView.ItemsSource = Books;
        }

        private void myListView_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            Book selectedBook = e.SelectedItem as Book;
            DisplayAlert("Alert", "You have been selected " + selectedBook.Title, "OK");
        }
    }
}
