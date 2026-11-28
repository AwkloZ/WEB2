using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace lab_7.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class searchController : ControllerBase
    {
        [HttpGet("{cat}")]
        public IEnumerable<MyBook> Get(int cat)
        {
            List<MyBook> li = new List<MyBook>();
            SqlConnection conn1 = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=LabsDB;Integrated Security=True;TrustServerCertificate=True");

            string sql;
            sql = "SELECT * FROM book where category ='" + cat + "' ";
            SqlCommand comm = new SqlCommand(sql, conn1);
            conn1.Open();
            SqlDataReader reader = comm.ExecuteReader();
            while (reader.Read())
            {
                li.Add(new MyBook { title = (string)reader["title"] });
            }
            reader.Close();
            conn1.Close();
            return li;
        }
    }
}
