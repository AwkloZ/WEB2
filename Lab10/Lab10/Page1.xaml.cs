using Microsoft.Data.SqlClient;

namespace Lab10;

public partial class Page1 : ContentPage
{
    List<BookCata> BookC = new List<BookCata>();
    public Page1()
    {
        InitializeComponent();
        BookC.Add(new BookCata
        { cataTitle = "Sience Books", ImageUrl = "book1.jpg", cata = 1 });
        BookC.Add(new BookCata
        { cataTitle = "Programming Books", ImageUrl = "book2.jpg", cata = 2 });
        BookC.Add(new BookCata
        { cataTitle = "Math Books", ImageUrl = "book3.jpg", cata = 3 });
        BookC.Add(new BookCata
        { cataTitle = "IT Books", ImageUrl = "book4.jpg", cata = 4 });
        BookC.Add(new BookCata
        { cataTitle = "General Books", ImageUrl = "book5.jpg", cata = 5 });
        BookC.Add(new BookCata
        { cataTitle = "Data Books", ImageUrl = "book6.jpg", cata = 6 });

        collView.ItemsSource = BookC;
    }
    void OnCollectionViewSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        BookCata current = (e.CurrentSelection.FirstOrDefault() as BookCata);

        List<Book> Books = new List<Book>();
        SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=LabsDB;Integrated Security=True;TrustServerCertificate=True");
        String sql;
        sql = "SELECT * FROM book where category = '" + current.cata + "'";
        SqlCommand comm = new SqlCommand(sql, con);
        con.Open();
        SqlDataReader reader = comm.ExecuteReader();
        while (reader.Read())
        {
            Books.Add(new Book
            {
                Title = (string)reader["title"],
                Price = Convert.ToInt32(reader["price"]),
                ImageUrl = (string)reader["imgfile"],
                info = reader["info"] as string
            });
        }
        reader.Close();
        con.Close();
        myListView.ItemsSource = Books;
    }

    private void myListView_ItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        Book selectedBook = e.SelectedItem as Book;
        if (selectedBook == null) return;
        selectedBook.quant = 1;
        Navigation.PushAsync(new Page2(selectedBook));
    }


}