# ?? Models - Modèles de données

**Responsable** : MEMBRE 2

## ?? Description
Ce dossier contient toutes les classes représentant les entités métier de l'application.

## ?? Fichiers à créer

### `Models.cs` contenant :

#### 1?? User (Utilisateur)
```csharp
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
```

#### 2?? Product (Produit)
```csharp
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
    public string FormattedPrice => $"{Price:C}";
}
```

#### 3?? Order (Commande)
```csharp
public class Order
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<OrderItem> OrderItems { get; set; }
    
    public string FormattedTotal => $"{TotalAmount:C}";
}
```

#### 4?? OrderItem (Ligne de commande)
```csharp
public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public Product Product { get; set; }
    
    public decimal Subtotal => Quantity * UnitPrice;
}
```

#### 5?? CartItem (Article panier)
```csharp
public class CartItem
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public DateTime AddedAt { get; set; }
    public Product Product { get; set; }
    
    public decimal LineTotal => Quantity * (Product?.Price ?? 0);
}
```

## ? Checklist
- [ ] User créé
- [ ] Product créé
- [ ] Order créé
- [ ] OrderItem créé
- [ ] CartItem créé
- [ ] Propriétés calculées ajoutées
- [ ] Documentation XML ajoutée
- [ ] Tests unitaires effectués

## ?? Contact
Pour toute question, contactez le chef de projet.
