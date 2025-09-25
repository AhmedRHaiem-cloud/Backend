using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using Backend.Models;

namespace Backend.Services
{
    public class ProductService
    {
        private readonly string connectionString;

        public ProductService()
        {
            connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        }

        public List<Product> GetAll()
        {
            var products = new List<Product>();
            
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var command = new SqlCommand("SELECT Id, Name, Price FROM dbo.Products", connection);
                
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        products.Add(new Product
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Price = reader.GetDecimal(2)
                        });
                    }
                }
            }
            
            return products;
        }

        public Product GetById(int id)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var command = new SqlCommand("SELECT Id, Name, Price FROM dbo.Products WHERE Id = @Id", connection);
                command.Parameters.AddWithValue("@Id", id);
                
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Product
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Price = reader.GetDecimal(2)
                        };
                    }
                }
            }
            
            return null;
        }

        public int Create(Product product)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var command = new SqlCommand(
                    "INSERT INTO dbo.Products (Name, Price) VALUES (@Name, @Price); SELECT SCOPE_IDENTITY();", 
                    connection);
                
                command.Parameters.AddWithValue("@Name", product.Name);
                command.Parameters.AddWithValue("@Price", product.Price);
                
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public bool Update(int id, Product product)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var command = new SqlCommand(
                    "UPDATE dbo.Products SET Name = @Name, Price = @Price WHERE Id = @Id", 
                    connection);
                
                command.Parameters.AddWithValue("@Id", id);
                command.Parameters.AddWithValue("@Name", product.Name);
                command.Parameters.AddWithValue("@Price", product.Price);
                
                return command.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int id)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var command = new SqlCommand("DELETE FROM dbo.Products WHERE Id = @Id", connection);
                command.Parameters.AddWithValue("@Id", id);
                
                return command.ExecuteNonQuery() > 0;
            }
        }

        public bool TestConnection()
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}