using Microsoft.Data.SqlClient;

namespace Lab10;

public partial class Page1 : ContentPage
{
    List<BookCata> BookC = new List<BookCata>();
    public Page1()
    {
        InitializeComponent();
        BookC.Add(new BookCata
        { cataTitle = "Pick Up", ImageUrl = "frapt.jpg", cata = 1 });
        BookC.Add(new BookCata
        { cataTitle = "Sedan", ImageUrl = "toto.jpg", cata = 2 });
        BookC.Add(new BookCata
        { cataTitle = "SUV", ImageUrl = "tery.jpg", cata = 3 });
        
        collView.ItemsSource = BookC;
    }
    void OnCollectionViewSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        BookCata current = (e.CurrentSelection.FirstOrDefault() as BookCata);

        List<Book> Books = new List<Book>();
        SqlConnection con = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\hp\\Documents\\FinalProject.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True");
        String sql;
        sql = "SELECT * FROM items where category = '" + current.cata + "'";
        SqlCommand comm = new SqlCommand(sql, con);
        con.Open();
        SqlDataReader reader = comm.ExecuteReader();
        while (reader.Read())
        {
            Books.Add(new Book
            {
                Title = (string)reader["name"],
                Price = Convert.IsDBNull(reader["price"]) ? 0 : (int)Convert.ToDecimal(reader["price"]),
                ImageUrl = "http://localhost:5075/images/" + (string)reader["imgfile"]
            });
        }
        reader.Close();
        con.Close();
        myListView.ItemsSource = Books;
    }

    private void myListView_ItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        Book selectedBook = e.SelectedItem as Book;
        selectedBook.quant = 1;
        Navigation.PushAsync(new Page2(selectedBook));
    }


}