
using Microsoft.Data.SqlClient;

namespace lab9_2
{
    public partial class MainPage : ContentPage
    {
        List<BookCata> BookC = new List<BookCata>();

        public MainPage()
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
                    Id = (int)reader["Id"],
                    Title = (string)reader["title"],
                    Price = Convert.ToInt32(reader["price"]),
                    ImageUrl = (string)reader["imgfile"]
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

            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=LabsDB;Integrated Security=True;TrustServerCertificate=True");
            string sql;
            //  string custname = Preferences.Get("cust_name", "Unknown"); // login Local Storage  - Preferences
            string custname = "ali";// should be assigned at login 
            sql = "insert into bookorder (custname,orderdate,total) values ( '" + custname + "' , '" + DateTime.Today.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture) + "', '" + selectedBook.Price + "' )";
            SqlCommand comm = new SqlCommand(sql, con);
            con.Open();
            comm.ExecuteNonQuery();

            sql = "UPDATE book  SET bookquantity  = bookquantity - 1  where  Id ='" + selectedBook.Id + "' ";
            comm = new SqlCommand(sql, con);
            comm.ExecuteNonQuery();
            con.Close();
            DisplayAlert("Alert", "Thank you for Purchasing " + selectedBook.Title + " You need to pay " + selectedBook.Price, "OK");


        }


    }
}
