namespace Lab10;
using Microsoft.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

    public partial class MainPage : ContentPage
    {
       

        public MainPage()
        {
            InitializeComponent();
            if (Preferences.ContainsKey("Name"))
            {
                Navigation.PushAsync(new Page1());
            }
        }

        private void Button_Clicked(object sender, EventArgs e) // login button
        {
        SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=LabsDB;Integrated Security=True;TrustServerCertificate=True");
        String sql;
        sql = "SELECT * FROM usertable where username = '" + txt1.Text + "'  and userpass = '" + txt2.Text + "' ";
        SqlCommand comm = new SqlCommand(sql, con);
        con.Open();
        SqlDataReader reader = comm.ExecuteReader();
        if (reader.Read())
        {
            Preferences.Set("Name", txt1.Text);
            Preferences.Set("Pass", txt2.Text);
            Navigation.PushAsync(new Page1());

        }
        else
            DisplayAlert("Alert", "Wrong username or password", "OK");

        reader.Close();
        con.Close();

       
            


        }

    }




