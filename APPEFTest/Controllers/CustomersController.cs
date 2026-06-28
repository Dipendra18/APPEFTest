using APPEFTest.Models;
using APPEFTest.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Text.RegularExpressions;

namespace APPEFTest.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        private readonly AppDbContext _context;
        public CustomersController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ GET: api/customers/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCustomer(int id)
        {
            //throw new Exception("Test exception");
            var customer = await _context.Customers.FindAsync(id);

            if (customer == null)
                return NotFound();

            return Ok(customer);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCustomer(int id, Customer updatedCustomer)
        {
            if (id != updatedCustomer.Id)
                return BadRequest();

            _context.Entry(updatedCustomer).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                if (!_context.Customers.Any(c => c.Id == id))
                    return NotFound();
                else
                {
                    var entry = ex.Entries.Single();
                    var dbValues = entry.GetDatabaseValues();
                    if(dbValues == null)
                        return NotFound();
                    var dbCustomer = (Customer)dbValues.ToObject();
                     return Conflict(new
                     {
                         Message = "Concurrency conflict occurred. The record has been modified by another user.",
                         CurrentValues = updatedCustomer,
                         DatabaseValues = dbCustomer
                     });

                }
            }
        }

        public void GetData()
        {
            //connection architecture
            var connection = new SqlConnection(@"Server=ALIPL1691\\SQLEXPRESS;Database=test2;Trusted_Connection=True;TrustServerCertificate=True;");
            connection.Open();
                var command = new SqlCommand("SELECT * FROM Customers", connection);
                var reader = command.ExecuteReader();
            //connection.Close();
            while (reader.Read())
            {
                Console.WriteLine(reader["id"].ToString());
                Console.WriteLine(reader["Name"].ToString());
            }
        }

        public void GetDataInDataset()
        {
            //connection architecture
            var connection = new SqlConnection(@"Server=ALIPL1691\\SQLEXPRESS;Database=test2;Trusted_Connection=True;TrustServerCertificate=True;");
            connection.Open();
            var dataAdapter = new SqlDataAdapter("SELECT * FROM Customers", connection);
            var dataSet = new DataSet();
            dataAdapter.Fill(dataSet);
            dataAdapter.Dispose();
            connection.Close();
        }

        public void updateDataInDataset()
        {
            //connection architecture
            var connection = new SqlConnection(@"Server=ALIPL1691\\SQLEXPRESS;Database=test2;Trusted_Connection=True;TrustServerCertificate=True;");
            connection.Open();
            var command = new SqlCommand("update Customers set name = @name where id = @id", connection);
            command.Parameters.AddWithValue("@name", "New Name");
            command.Parameters.AddWithValue("@id", 1);
            command.ExecuteNonQuery();
            connection.Close();
        }

        public string selectdata(string name)  //"amit";delete from Customers
        {
            if (!string.IsNullOrEmpty(name)) return null;
            if (name.Length > 10) return "name length is grater then 10";
            if(Regex.IsMatch(name, @"^[a-zA-Z]+$")) { }

            // select * from Customers where name = "amit";delete from Customers
            var connection = new SqlConnection(@"Server=ALIPL1691\\SQLEXPRESS;Database=test2;Trusted_Connection=True;TrustServerCertificate=True;");
            connection.Open();
            var command = new SqlCommand($"select * from Customers where name ={name}", connection);
            var reader = command.ExecuteReader();
            while (reader.Read())
            {
                Console.WriteLine(reader["id"].ToString());
                Console.WriteLine(reader["Name"].ToString());
            }

            return "success";
        }
    }
}
