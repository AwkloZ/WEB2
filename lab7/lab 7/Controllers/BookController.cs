using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace lab_7.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        [HttpPost]
        public string Post([FromBody] book bk)
        {
            var ti = bk.title;
            var desc = bk.description;
            int pr = bk.price;

            SqlConnection conn1 = new SqlConnection("Data Source=huss\\SQLEXPRESS;Initial Catalog=lab7;Integrated Security=True;TrustServerCertificate=True");

            string sql;
            sql = "insert into book (title,description, price)  values  ('" + ti + "','" + desc + "','" + pr + "' )";
            SqlCommand comm = new SqlCommand(sql, conn1);
            conn1.Open();
            comm.ExecuteNonQuery();

            conn1.Close();

            return ("book Successfully added ");
        }
        [HttpGet("{title}")]
        public book Get(string title)
        {
            SqlConnection conn1 = new SqlConnection("Data Source=huss\\SQLEXPRESS;Initial Catalog=lab7;Integrated Security=True;TrustServerCertificate=True");

            string sql;
            sql = "SELECT * FROM book where title ='" + title + "' ";
            SqlCommand comm = new SqlCommand(sql, conn1);
            conn1.Open();
            SqlDataReader reader = comm.ExecuteReader();
            book bk = new book();
            if (reader.Read())
            {
                bk.title = (string)reader["title"];
                bk.description = (string)reader["description"];
                bk.price = (int)reader["price"];

            }

            reader.Close();
            conn1.Close();
            return (bk);
        }


    }
}
