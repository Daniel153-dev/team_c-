using System;
using System.Collections.Generic;

namespace Nithadiene.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public DateTime CreatedAt { get; set; }
        
        public bool IsAdmin => Role == "Admin";
        public bool IsClient => Role == "Client";
    }

    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public string Category { get; set; }
        public string ImageUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
        
        // Propriétés calculées
        public bool IsLowStock => StockQuantity <= 5;
        public bool IsOutOfStock => StockQuantity == 0;
        public string StockStatus
        {
            get
            {
                if (IsOutOfStock) return "Rupture de stock";
                if (IsLowStock) return "Stock faible";
                return "En stock";
            }
        }
        public string FormattedPrice => $"{Price:C}";
    }

    public class Order
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        
        // Propriétés calculées
        public string FormattedTotal => $"{TotalAmount:C}";
        public bool IsPending => Status == "Pending";
        public bool IsCompleted => Status == "Completed";
        public bool IsCancelled => Status == "Cancelled";
        public int TotalItems => OrderItems?.Count ?? 0;
    }

    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public Product Product { get; set; }
        
        // Propriétés calculées
        public decimal LineTotal => Quantity * UnitPrice;
        public string FormattedLineTotal => $"{LineTotal:C}";
        public decimal Subtotal => LineTotal;
        public string ProductName => Product?.Name ?? "Produit inconnu";
    }

    public class CartItem
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public DateTime AddedAt { get; set; }
        public Product Product { get; set; }
        
        // Propriétés calculées
        public decimal LineTotal => Quantity * (Product?.Price ?? 0);
        public string FormattedLineTotal => $"{LineTotal:C}";
    }
}
