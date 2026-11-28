using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace lab_7.Controllers
{
    [ApiExplorerSettings(IgnoreApi = true)]
    public class booksController : Controller
    {
        string conStr = "Data Source=.\\SQLEXPRESS;Initial Catalog=LabsDB;Integrated Security=True;TrustServerCertificate=True";

        // GET: books/SearchAll
        [HttpGet]
        public IActionResult SearchAll()
        {
            ViewBag.Catag = GetCategories();
            return View(new book());
        }

        // POST: books/SearchAll
        [HttpPost]
        public IActionResult SearchAll(string tit)
        {
            ViewBag.Catag = GetCategories();
            book bk = new book();

            SqlConnection conn1 = new SqlConnection(conStr);
            string sql;
            sql = "SELECT * FROM book where title ='" + tit + "' ";
            SqlCommand comm = new SqlCommand(sql, conn1);
            conn1.Open();
            SqlDataReader reader = comm.ExecuteReader();
            if (reader.Read())
            {
                bk.Id = (int)reader["Id"];
                bk.title = (string)reader["title"];
                bk.info = (string)reader["info"];
                bk.price = (decimal)reader["price"];
                bk.discount = (string)reader["discount"];
                bk.pubdate = (DateTime)reader["pubdate"];
                bk.category = (int)reader["category"];
                bk.bookquantity = (int)reader["bookquantity"];
                bk.imgfile = (string)reader["imgfile"];
            }
            reader.Close();
            conn1.Close();
            return View(bk);
        }

        private List<mycata> GetCategories()
        {
            List<mycata> li = new List<mycata>();
            SqlConnection conn1 = new SqlConnection(conStr);
            SqlCommand comm = new SqlCommand("SELECT * FROM categories", conn1);
            conn1.Open();
            SqlDataReader reader = comm.ExecuteReader();
            while (reader.Read())
            {
                li.Add(new mycata { Id = (int)reader["Id"], category = (string)reader["category"] });
            }
            reader.Close();
            conn1.Close();
            return li;
        }
    }
}
