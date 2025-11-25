using System;
using System.Collections.Generic;
using System.Data.SQLite;
using Nithadiene.Models;

namespace Nithadiene.Repositories
{
    public interface ICartRepository
    {
        List<CartItem> GetCartItems(int userId);
        void AddToCart(int userId, int productId, int quantity);
        void UpdateQuantity(int cartItemId, int quantity);
        void UpdateCartItemQuantity(int userId, int productId, int quantity);
        void RemoveFromCart(int cartItemId);
        void RemoveFromCart(int userId, int productId);
        void ClearCart(int userId);
        int GetCartItemsCount(int userId);
        decimal GetCartTotal(int userId);
    }

    public class CartRepository : ICartRepository
    {
        private readonly IProductRepository _productRepository;

        public CartRepository(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public List<CartItem> GetCartItems(int userId)
        {
            var cartItems = new List<CartItem>();

            using (var connection = DatabaseManager.GetConnection())
            {
                connection.Open();
                var command = new SQLiteCommand(@"
                    SELECT * FROM CartItems 
                    WHERE UserId = @UserId 
                    ORDER BY AddedAt DESC", connection);
                command.Parameters.AddWithValue("@UserId", userId);

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var cartItem = new CartItem
                        {
                            Id = reader.GetInt32(0),
                            UserId = reader.GetInt32(1),
                            ProductId = reader.GetInt32(2),
                            Quantity = reader.GetInt32(3),
                            AddedAt = reader.GetDateTime(4)
                        };
                        
                        // Charger le produit associé
                        cartItem.Product = _productRepository.GetProductById(cartItem.ProductId);
                        cartItems.Add(cartItem);
                    }
                }
            }
            return cartItems;
        }

        public void AddToCart(int userId, int productId, int quantity)
        {
            using (var connection = DatabaseManager.GetConnection())
            {
                connection.Open();

                // Vérifier si le produit existe déjà dans le panier
                var checkCommand = new SQLiteCommand(@"
                    SELECT Id, Quantity FROM CartItems 
                    WHERE UserId = @UserId AND ProductId = @ProductId", connection);
                checkCommand.Parameters.AddWithValue("@UserId", userId);
                checkCommand.Parameters.AddWithValue("@ProductId", productId);

                using (var reader = checkCommand.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        // Mettre à jour la quantité
                        int existingId = reader.GetInt32(0);
                        int existingQuantity = reader.GetInt32(1);
                        reader.Close();

                        var updateCommand = new SQLiteCommand(
                            "UPDATE CartItems SET Quantity = @Quantity WHERE Id = @Id", connection);
                        updateCommand.Parameters.AddWithValue("@Id", existingId);
                        updateCommand.Parameters.AddWithValue("@Quantity", existingQuantity + quantity);
                        updateCommand.ExecuteNonQuery();
                    }
                    else
                    {
                        reader.Close();

                        // Ajouter un nouvel item
                        var insertCommand = new SQLiteCommand(@"
                            INSERT INTO CartItems (UserId, ProductId, Quantity)
                            VALUES (@UserId, @ProductId, @Quantity)", connection);
                        insertCommand.Parameters.AddWithValue("@UserId", userId);
                        insertCommand.Parameters.AddWithValue("@ProductId", productId);
                        insertCommand.Parameters.AddWithValue("@Quantity", quantity);
                        insertCommand.ExecuteNonQuery();
                    }
                }
            }
        }

        public void UpdateQuantity(int cartItemId, int quantity)
        {
            using (var connection = DatabaseManager.GetConnection())
            {
                connection.Open();
                var command = new SQLiteCommand(
                    "UPDATE CartItems SET Quantity = @Quantity WHERE Id = @Id", connection);
                command.Parameters.AddWithValue("@Id", cartItemId);
                command.Parameters.AddWithValue("@Quantity", quantity);
                command.ExecuteNonQuery();
            }
        }

        public void UpdateCartItemQuantity(int userId, int productId, int quantity)
        {
            using (var connection = DatabaseManager.GetConnection())
            {
                connection.Open();
                var command = new SQLiteCommand(@"
                    UPDATE CartItems SET Quantity = @Quantity 
                    WHERE UserId = @UserId AND ProductId = @ProductId", connection);
                command.Parameters.AddWithValue("@UserId", userId);
                command.Parameters.AddWithValue("@ProductId", productId);
                command.Parameters.AddWithValue("@Quantity", quantity);
                command.ExecuteNonQuery();
            }
        }

        public void RemoveFromCart(int cartItemId)
        {
            using (var connection = DatabaseManager.GetConnection())
            {
                connection.Open();
                var command = new SQLiteCommand(
                    "DELETE FROM CartItems WHERE Id = @Id", connection);
                command.Parameters.AddWithValue("@Id", cartItemId);
                command.ExecuteNonQuery();
            }
        }

        public void RemoveFromCart(int userId, int productId)
        {
            using (var connection = DatabaseManager.GetConnection())
            {
                connection.Open();
                var command = new SQLiteCommand(@"
                    DELETE FROM CartItems 
                    WHERE UserId = @UserId AND ProductId = @ProductId", connection);
                command.Parameters.AddWithValue("@UserId", userId);
                command.Parameters.AddWithValue("@ProductId", productId);
                command.ExecuteNonQuery();
            }
        }

        public void ClearCart(int userId)
        {
            using (var connection = DatabaseManager.GetConnection())
            {
                connection.Open();
                var command = new SQLiteCommand(
                    "DELETE FROM CartItems WHERE UserId = @UserId", connection);
                command.Parameters.AddWithValue("@UserId", userId);
                command.ExecuteNonQuery();
            }
        }

        public int GetCartItemsCount(int userId)
        {
            using (var connection = DatabaseManager.GetConnection())
            {
                connection.Open();
                var command = new SQLiteCommand(
                    "SELECT SUM(Quantity) FROM CartItems WHERE UserId = @UserId", connection);
                command.Parameters.AddWithValue("@UserId", userId);

                var result = command.ExecuteScalar();
                return result == DBNull.Value ? 0 : Convert.ToInt32(result);
            }
        }

        public decimal GetCartTotal(int userId)
        {
            var cartItems = GetCartItems(userId);
            decimal total = 0;

            foreach (var item in cartItems)
            {
                total += item.LineTotal;
            }

            return total;
        }
    }
}
