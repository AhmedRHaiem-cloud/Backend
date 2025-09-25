using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Http;
using Backend.Models;
using System.Web;

namespace Backend.Controllers
{
    [RoutePrefix("api/products")]
    public class ProductsController : ApiController
    {
        private readonly string connectionString;

        public ProductsController()
        {
            connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        }

        // GET api/products
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAllProducts()
        {
            try
            {
                var products = new List<Product>();
                
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    var command = new SqlCommand("SELECT Id, Name, Price, Quantity FROM dbo.Products", connection);
                    
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            products.Add(new Product
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Price = reader.GetDecimal(2),
                                Quantity = reader.GetInt32(3)
                            });
                        }
                    }
                }
                
                return Ok(products);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // OPTIONS api/products
        [HttpOptions]
        [Route("")]
        public IHttpActionResult Options()
        {
            return Ok();
        }

        // OPTIONS api/products/{id}
        [HttpOptions]
        [Route("{id:int}")]
        public IHttpActionResult Options(int id)
        {
            return Ok();
        }

        // GET api/products/5
        [HttpGet]
        [Route("{id:int}")]
        public IHttpActionResult GetProduct(int id)
        {
            try
            {
                Product product = null;
                
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    var command = new SqlCommand("SELECT Id, Name, Price, Quantity FROM dbo.Products WHERE Id = @Id", connection);
                    command.Parameters.AddWithValue("@Id", id);
                    
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            product = new Product
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Price = reader.GetDecimal(2),
                                Quantity = reader.GetInt32(3)
                            };
                        }
                    }
                }
                
                if (product == null)
                {
                    return NotFound();
                }
                
                return Ok(product);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // POST api/products
        [HttpPost]
        [Route("")]
        public IHttpActionResult CreateProduct([FromBody] Product product)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                int newId;
                
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    var command = new SqlCommand(
                        "INSERT INTO dbo.Products (Name, Price, Quantity) VALUES (@Name, @Price, @Quantity); SELECT SCOPE_IDENTITY();", 
                        connection);
                    
                    command.Parameters.AddWithValue("@Name", product.Name);
                    command.Parameters.AddWithValue("@Price", product.Price);
                    command.Parameters.AddWithValue("@Quantity", product.Quantity);
                    
                    newId = Convert.ToInt32(command.ExecuteScalar());
                }
                
                product.Id = newId;
                return Created($"api/products/{newId}", product);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // PUT api/products/5
        [HttpPut]
        [Route("{id:int}")]
        public IHttpActionResult UpdateProduct(int id, [FromBody] Product product)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                int rowsAffected;
                
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    var command = new SqlCommand(
                        "UPDATE dbo.Products SET Name = @Name, Price = @Price, Quantity = @Quantity WHERE Id = @Id", 
                        connection);
                    
                    command.Parameters.AddWithValue("@Id", id);
                    command.Parameters.AddWithValue("@Name", product.Name);
                    command.Parameters.AddWithValue("@Price", product.Price);
                    command.Parameters.AddWithValue("@Quantity", product.Quantity);
                    
                    rowsAffected = command.ExecuteNonQuery();
                }
                
                if (rowsAffected == 0)
                {
                    return NotFound();
                }
                
                product.Id = id;
                return Ok(product);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // DELETE api/products/5
        [HttpDelete]
        [Route("{id:int}")]
        public IHttpActionResult DeleteProduct(int id)
        {
            try
            {
                int rowsAffected;
                
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    var command = new SqlCommand("DELETE FROM dbo.Products WHERE Id = @Id", connection);
                    command.Parameters.AddWithValue("@Id", id);
                    
                    rowsAffected = command.ExecuteNonQuery();
                }
                
                if (rowsAffected == 0)
                {
                    return NotFound();
                }
                
                return Ok(new { message = "Product deleted successfully" });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // GET api/products/test-connection
        [HttpGet]
        [Route("test-connection")]
        public IHttpActionResult TestConnection()
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    var command = new SqlCommand("SELECT 1", connection);
                    var result = command.ExecuteScalar();
                    
                    return Ok(new { 
                        success = true, 
                        message = "Connexion à la base de données réussie",
                        server = connection.DataSource,
                        database = connection.Database
                    });
                }
            }
            catch (Exception ex)
            {
                return Ok(new { 
                    success = false, 
                    message = $"Erreur de connexion: {ex.Message}",
                    connectionString = connectionString.Replace("Password=", "Password=***")
                });
            }
        }
    }
}