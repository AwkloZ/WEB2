using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Data.SqlClient;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace lab7.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class searchController : ControllerBase
    {
      
        [HttpGet("{cat}")]
        public IEnumerable<mybook> Get(int cat)
        {
            List<mybook> li = new List<mybook>();
            SqlConnection conn1 = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\walee\\OneDrive\\المستندات\\Lab3.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False");


            string sql;
            sql = "SELECT * FROM book where category ='" + cat + "' ";
            SqlCommand comm = new SqlCommand(sql, conn1);
            conn1.Open();
            SqlDataReader reader = comm.ExecuteReader();

            while (reader.Read())
            {
                li.Add(new mybook
                {
                    title = (string)reader["title"],
                });

            }

            reader.Close();
            conn1.Close();
            return li;
        }

       
    


}
}
