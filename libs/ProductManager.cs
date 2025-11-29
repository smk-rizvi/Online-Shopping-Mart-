using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace ShoppingLib
{
    public class ProductManager
    {
        private readonly string _connectionString;
        private readonly string _passwordHash;
        private bool _isAuthenticated = false;
        
        /// <summary>
        /// Initializes the ProductManager with database connection
        /// </summary>
        /// <param name="connectionString">PostgreSQL connection string</param>
        /// <param name="accessPassword">Password to access DLL functions</param>
        public ProductManager(string connectionString, string accessPassword)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Connection string cannot be null or empty", nameof(connectionString));
                
            if (string.IsNullOrWhiteSpace(accessPassword))
                throw new ArgumentException("Access password cannot be null or empty", nameof(accessPassword));
            
            _connectionString = connectionString;
            _passwordHash = BCrypt.Net.BCrypt.HashPassword(accessPassword);
        }
        
        /// <summary>
        /// Authenticates access to the DLL
        /// </summary>
        /// <param name="password">Password to authenticate</param>
        /// <returns>True if authentication successful</returns>
        public bool Authenticate(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return false;
                
            try
            {
                _isAuthenticated = BCrypt.Net.BCrypt.Verify(password, _passwordHash);
                return _isAuthenticated;
            }
            catch
            {
                _isAuthenticated = false;
                return false;
            }
        }
        
        /// <summary>
        /// Verifies if the user is authenticated before performing operations
        /// </summary>
        private void EnsureAuthenticated()
        {
            if (!_isAuthenticated)
                throw new UnauthorizedAccessException("User is not authenticated. Call Authenticate() first.");
        }
        
        /// <summary>
        /// CREATE: Adds a new product to the database
        /// </summary>
        public int CreateProduct(string name, string description, decimal price, int stock, string category = null, string imageUrl = null)
        {
            EnsureAuthenticated();
            
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Product name cannot be null or empty", nameof(name));
                
            if (price < 0)
                throw new ArgumentException("Price cannot be negative", nameof(price));
                
            if (stock < 0)
                throw new ArgumentException("Stock cannot be negative", nameof(stock));
            
            using var conn = new NpgsqlConnection(_connectionString);
            conn.Open();
            
            using var cmd = new NpgsqlCommand(
                @"INSERT INTO products (name, description, price, stock, category, image_url) 
                  VALUES (@name, @description, @price, @stock, @category, @imageUrl) 
                  RETURNING id", conn);
            
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@description", description ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@price", price);
            cmd.Parameters.AddWithValue("@stock", stock);
            cmd.Parameters.AddWithValue("@category", category ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@imageUrl", imageUrl ?? (object)DBNull.Value);
            
            var result = cmd.ExecuteScalar();
            return Convert.ToInt32(result);
        }
        
        /// <summary>
        /// READ: Gets a product by ID
        /// </summary>
        public Dictionary<string, object> GetProductById(int productId)
        {
            EnsureAuthenticated();
            
            using var conn = new NpgsqlConnection(_connectionString);
            conn.Open();
            
            using var cmd = new NpgsqlCommand(
                "SELECT id, name, description, price, stock, category, image_url, created_at FROM products WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@id", productId);
            
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Dictionary<string, object>
                {
                    ["id"] = reader.GetInt32(0),
                    ["name"] = reader.GetString(1),
                    ["description"] = reader.IsDBNull(2) ? null : reader.GetString(2),
                    ["price"] = reader.GetDecimal(3),
                    ["stock"] = reader.GetInt32(4),
                    ["category"] = reader.IsDBNull(5) ? null : reader.GetString(5),
                    ["image_url"] = reader.IsDBNull(6) ? null : reader.GetString(6),
                    ["created_at"] = reader.GetDateTime(7)
                };
            }
            
            return null;
        }
        
        /// <summary>
        /// READ: Gets all products
        /// </summary>
        public List<Dictionary<string, object>> GetAllProducts()
        {
            EnsureAuthenticated();
            
            var products = new List<Dictionary<string, object>>();
            
            using var conn = new NpgsqlConnection(_connectionString);
            conn.Open();
            
            using var cmd = new NpgsqlCommand(
                "SELECT id, name, description, price, stock, category, image_url, created_at FROM products ORDER BY name", conn);
            
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                products.Add(new Dictionary<string, object>
                {
                    ["id"] = reader.GetInt32(0),
                    ["name"] = reader.GetString(1),
                    ["description"] = reader.IsDBNull(2) ? null : reader.GetString(2),
                    ["price"] = reader.GetDecimal(3),
                    ["stock"] = reader.GetInt32(4),
                    ["category"] = reader.IsDBNull(5) ? null : reader.GetString(5),
                    ["image_url"] = reader.IsDBNull(6) ? null : reader.GetString(6),
                    ["created_at"] = reader.GetDateTime(7)
                });
            }
            
            return products;
        }
        
        /// <summary>
        /// UPDATE: Updates an existing product
        /// </summary>
        public bool UpdateProduct(int productId, string name = null, string description = null, 
                                 decimal? price = null, int? stock = null, string category = null, string imageUrl = null)
        {
            EnsureAuthenticated();
            
            var updates = new List<string>();
            var parameters = new List<NpgsqlParameter>();
            
            if (!string.IsNullOrWhiteSpace(name))
            {
                updates.Add("name = @name");
                parameters.Add(new NpgsqlParameter("@name", name));
            }
            
            if (description != null)
            {
                updates.Add("description = @description");
                parameters.Add(new NpgsqlParameter("@description", description));
            }
            
            if (price.HasValue)
            {
                if (price.Value < 0)
                    throw new ArgumentException("Price cannot be negative", nameof(price));
                updates.Add("price = @price");
                parameters.Add(new NpgsqlParameter("@price", price.Value));
            }
            
            if (stock.HasValue)
            {
                if (stock.Value < 0)
                    throw new ArgumentException("Stock cannot be negative", nameof(stock));
                updates.Add("stock = @stock");
                parameters.Add(new NpgsqlParameter("@stock", stock.Value));
            }
            
            if (category != null)
            {
                updates.Add("category = @category");
                parameters.Add(new NpgsqlParameter("@category", category));
            }
            
            if (imageUrl != null)
            {
                updates.Add("image_url = @imageUrl");
                parameters.Add(new NpgsqlParameter("@imageUrl", imageUrl));
            }
            
            if (updates.Count == 0)
                return false;
            
            updates.Add("updated_at = CURRENT_TIMESTAMP");
            
            using var conn = new NpgsqlConnection(_connectionString);
            conn.Open();
            
            var sql = $"UPDATE products SET {string.Join(", ", updates)} WHERE id = @id";
            using var cmd = new NpgsqlCommand(sql, conn);
            
            parameters.Add(new NpgsqlParameter("@id", productId));
            cmd.Parameters.AddRange(parameters.ToArray());
            
            return cmd.ExecuteNonQuery() > 0;
        }
        
        /// <summary>
        /// DELETE: Deletes a product by ID
        /// </summary>
        public bool DeleteProduct(int productId)
        {
            EnsureAuthenticated();
            
            using var conn = new NpgsqlConnection(_connectionString);
            conn.Open();
            
            using var cmd = new NpgsqlCommand("DELETE FROM products WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@id", productId);
            
            return cmd.ExecuteNonQuery() > 0;
        }
        
        /// <summary>
        /// Searches products by name, description, or category
        /// </summary>
        public List<Dictionary<string, object>> SearchProducts(string searchTerm)
        {
            EnsureAuthenticated();
            
            if (string.IsNullOrWhiteSpace(searchTerm))
                return GetAllProducts();
            
            var products = new List<Dictionary<string, object>>();
            
            using var conn = new NpgsqlConnection(_connectionString);
            conn.Open();
            
            using var cmd = new NpgsqlCommand(
                @"SELECT id, name, description, price, stock, category, image_url, created_at 
                  FROM products 
                  WHERE LOWER(name) LIKE LOWER(@search) 
                     OR LOWER(description) LIKE LOWER(@search) 
                     OR LOWER(category) LIKE LOWER(@search)
                  ORDER BY name", conn);
            
            cmd.Parameters.AddWithValue("@search", $"%{searchTerm}%");
            
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                products.Add(new Dictionary<string, object>
                {
                    ["id"] = reader.GetInt32(0),
                    ["name"] = reader.GetString(1),
                    ["description"] = reader.IsDBNull(2) ? null : reader.GetString(2),
                    ["price"] = reader.GetDecimal(3),
                    ["stock"] = reader.GetInt32(4),
                    ["category"] = reader.IsDBNull(5) ? null : reader.GetString(5),
                    ["image_url"] = reader.IsDBNull(6) ? null : reader.GetString(6),
                    ["created_at"] = reader.GetDateTime(7)
                });
            }
            
            return products;
        }
    }
}