
using Microsoft.Data.SqlClient;

namespace Lab9_3
{
    public partial class MainPage : ContentPage
    {
        List<Pizza> Pizzas = new List<Pizza>();
        public MainPage()
        {
            InitializeComponent();
          
            Pizzas.Add(new Pizza { Title = "Pepperoni", Price = 50, ImageUrl = "pepperoni.jpg", quant = 0 });
            Pizzas.Add(new Pizza { Title = "Cheese", Price = 50, ImageUrl = "cheese.jpg", quant = 0 });
            Pizzas.Add(new Pizza { Title = "Neapolitan", Price = 40, ImageUrl = "neapolitan.jpg", quant = 0 });
            Pizzas.Add(new Pizza { Title = "Soppressata", Price = 45, ImageUrl = "soppressata.jpg", quant = 0 });
            Pizzas.Add(new Pizza { Title = "Garlic", Price = 50, ImageUrl = "garlic.jpg", quant = 0 });
            Pizzas.Add(new Pizza { Title = "Cola", Price = 5, ImageUrl = "drink.jpg", quant = 0 });
            collView.ItemsSource = Pizzas;

        }

        private void Button_Clicked(object sender, EventArgs e)
        {

            int tot = 0;
            foreach (var pizza in Pizzas.ToList())
            {
                if (pizza.quant > 0) tot = tot + (pizza.quant * pizza.Price);
            }
            SqlConnection con = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\hp\\Documents\\Lab3.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True");
            string sql = "";
            string custname = "Aiman";
            sql = "insert into porder (custname,orderdate,total) values ( '" + custname + "' , '" + DateTime.Today + "', '" + tot + "'  )";
            con.Open();
            SqlCommand comm = new SqlCommand(sql, con);
            comm.ExecuteNonQuery();
            con.Close();
            sql = "select * from porder  where custname= '" + custname + "'  order by id desc ";
            int ordid = 0;
            comm = new SqlCommand(sql, con);
            con.Open();
            SqlDataReader reader = comm.ExecuteReader();
            if (reader.Read())
            { ordid = (int)reader["id"]; }
            reader.Close();
            con.Close();
            foreach (var pizza in Pizzas.ToList())
            {
                if (pizza.quant > 0)
                {
                    sql = "insert into  orderline (orderid,itemname,itemquant,itemprice) values ( '" + ordid + "'  ,'" + pizza.Title + "' ,'" + pizza.quant + "','" + pizza.Price + "') ";
                    comm = new SqlCommand(sql, con);
                    con.Open();
                    comm.ExecuteNonQuery();
                    con.Close();
                }
            }
            DisplayAlert("Alert", "Thank You for your purchase you need to pay" + tot, "OK");
        }
    }

}

