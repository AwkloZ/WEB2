using System.Data.SqlClient;
using System.Diagnostics;
using Lab3.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab3.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;


        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }



        // ----------- InsertPhone -----------
        [HttpGet]
        public IActionResult InsertPhone()
        {
            return View();
        }

        [HttpPost]
        public IActionResult InsertPhone(string na, int nu)
        {
            var builder = WebApplication.CreateBuilder();
            string conStr = builder.Configuration.GetConnectionString("lab3db");
            using (SqlConnection conn = new SqlConnection(conStr))
            {
                string sql = "INSERT INTO phone (username, usernumber) VALUES (@na, @nu)";
                SqlCommand comm = new SqlCommand(sql, conn);
                comm.Parameters.AddWithValue("@na", na);
                comm.Parameters.AddWithValue("@nu", nu);

                conn.Open();
                comm.ExecuteNonQuery();
            }

            ViewData["message"] = "Successfully inserted!";
            return View();
        }

        // ----------- Registration -----------
        [HttpGet]
        public IActionResult Registration()
        {
            return View();
        }

      

        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();
            Client usrc = new Client();
            var builder = WebApplication.CreateBuilder();
            string conStr = builder.Configuration.GetConnectionString("lab3db");
            SqlConnection conn = new SqlConnection(conStr) ; string sql ;
            sql = "select * from Client where id ='" + id + "' ";
            SqlCommand comm = new SqlCommand(sql, conn);
            conn.Open();
            SqlDataReader reader = comm.ExecuteReader();
            if (reader.Read())
            {
                usrc.id = (int)reader["Id"];
                usrc.name = (string)reader["name"];
               usrc.age = (int)reader["age"];
               // usrc.age = (string)reader["age"];
                usrc.job = (string)reader["job"];
                usrc.married = (bool)reader["married"];
                usrc.gender = (string)reader["gender"];
              
               // usrc.role = (string)reader["role"];
            }
            reader.Close();
            conn.Close();
            return View(usrc);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit([Bind("id,name,age,job,gender,married")] Client usrc)
        {
            var builder = WebApplication.CreateBuilder();
            string conStr = builder.Configuration.GetConnectionString("lab3db");

            SqlConnection conn = new SqlConnection(conStr);
            string sql =
                "UPDATE client SET name=@n, age=@a, job=@j, gender=@g, married=@m WHERE id=@id";

            SqlCommand comm = new SqlCommand(sql, conn);
            comm.Parameters.AddWithValue("@n", usrc.name);
            comm.Parameters.AddWithValue("@a", usrc.age);
            comm.Parameters.AddWithValue("@j", usrc.job);
            comm.Parameters.AddWithValue("@g", usrc.gender);
            comm.Parameters.AddWithValue("@m", usrc.married);
            comm.Parameters.AddWithValue("@id", usrc.id);

            conn.Open();
            comm.ExecuteNonQuery();
            conn.Close();

            ViewData["Message"] = "Successfully edited";
            return View();
        }


        [HttpPost]
        public IActionResult Registration([Bind("name,age,job,gender,married")] Client cli)
        {
            var builder = WebApplication.CreateBuilder();
            string conStr = builder.Configuration.GetConnectionString("lab3db");

            using (SqlConnection conn = new SqlConnection(conStr))
            {
                conn.Open();

                string sql = "SELECT * FROM Client WHERE name = @name";
                SqlCommand comm = new SqlCommand(sql, conn);
                comm.Parameters.AddWithValue("@name", cli.name);

                SqlDataReader reader = comm.ExecuteReader();

                if (reader.Read())
                {
                    ViewData["message"] = "Name already exists";
                    reader.Close();
                }
                else
                {
                    reader.Close();
                    sql = "INSERT INTO Client (name, age, job, married, gender) VALUES (@name, @age, @job, @married, @gender)";
                    comm = new SqlCommand(sql, conn);
                    comm.Parameters.AddWithValue("@name", cli.name);
                    comm.Parameters.AddWithValue("@age", cli.age);
                    comm.Parameters.AddWithValue("@job", cli.job);
                    comm.Parameters.AddWithValue("@married", cli.married);
                    comm.Parameters.AddWithValue("@gender", cli.gender);

                    comm.ExecuteNonQuery();
                    ViewData["message"] = "Successfully added";
                }
            }

            return View();
        }
        public IActionResult getcustomers()
        {
            List<Client> li = new List<Client>();
            var builder = WebApplication.CreateBuilder();
            string conStr = builder.Configuration.GetConnectionString("lab3db");
            SqlConnection conn = new SqlConnection(conStr);
            string sql;
            sql = "SELECT * FROM client";
            SqlCommand comm = new SqlCommand(sql, conn);

            conn.Open();
            SqlDataReader reader = comm.ExecuteReader();

            while (reader.Read())
            {
                li.Add(new Client
                {
                    id = (int)reader["Id"],
                    name = (string)reader["name"],
                    age = (int)reader["age"],
                    job = reader["job"] as string,
                    gender = reader["gender"] as string,
                    married = (bool)reader["married"]
                });
            }
            reader.Close();
            conn.Close();

            return View(li);
        }


        // ----------- Default Pages -----------
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
