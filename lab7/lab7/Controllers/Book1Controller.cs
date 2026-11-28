using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace lab7.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class book1Controller : ControllerBase
    {
        [HttpPost]
        public string Post([FromBody] book1 bk)
        {
            var tt = bk.title;
            var dd = bk.description;
            var pp = bk.price;

            SqlConnection conn1 = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\pc\\Documents\\fahad.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=True;");

            string sql;
            sql = "insert into book (title,info,price,pubdate) values ('" + tt + "','" + dd + "'," + pp + ",'" + DateTime.Now.ToString("yyyy-MM-dd") + "')";
            SqlCommand comm = new SqlCommand(sql, conn1);
            conn1.Open();
            comm.ExecuteNonQuery();
            conn1.Close();

            return ("Book Successfully added");
        }

        [HttpGet("{title}")]
        public book1 Get(string title)
        {
            SqlConnection conn1 = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\pc\\Documents\\fahad.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=True;");

            string sql;
            sql = "SELECT * FROM book where title = '" + title + "'";
            SqlCommand comm = new SqlCommand(sql, conn1);
            conn1.Open();
            SqlDataReader reader = comm.ExecuteReader();
            book1 pp = new book1();

            if (reader.Read())
            {
                pp.title = reader["title"] != DBNull.Value ? (string)reader["title"] : string.Empty;
                pp.description = reader["info"] != DBNull.Value ? (string)reader["info"] : string.Empty;
                pp.price = reader["price"] != DBNull.Value ? Convert.ToInt32(reader["price"]) : 0;
            }

            reader.Close();
            conn1.Close();
            return (pp);
        }
    }
}