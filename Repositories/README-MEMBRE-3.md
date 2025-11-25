# ??? Repositories - Accès aux données

**Responsable** : MEMBRE 3

## ?? Description
Ce dossier contient les classes qui interagissent directement avec la base de données SQLite.

## ?? Fichiers à créer

### 1?? UserRepository.cs
**Fonctions à implémenter :**
```csharp
public interface IUserRepository
{
    User GetById(int id);
    User GetByUsername(string username);
    User GetByEmail(string email);
    void Add(User user);
    void Update(User user);
    void Delete(int id);
    List<User> GetAll();
    bool UsernameExists(string username);
    bool EmailExists(string email);
}
```

### 2?? ProductRepository.cs
**Fonctions à implémenter :**
```csharp
public interface IProductRepository
{
    Product GetProductById(int id);
    List<Product> GetAllProducts();
    List<Product> GetActiveProducts();
    void AddProduct(Product product);
    void UpdateProduct(Product product);
    void DeleteProduct(int id);
    void UpdateStock(int productId, int quantity);
    List<string> GetCategories();
}
```

### 3?? CartRepository.cs
**Fonctions à implémenter :**
```csharp
public interface ICartRepository
{
    List<CartItem> GetCartItems(int userId);
    void AddToCart(int userId, int productId, int quantity);
    void UpdateCartItemQuantity(int userId, int productId, int quantity);
    void RemoveFromCart(int userId, int productId);
    void ClearCart(int userId);
    int GetCartItemsCount(int userId);
    decimal GetCartTotal(int userId);
}
```

### 4?? OrderRepository.cs
**Fonctions à implémenter :**
```csharp
public interface IOrderRepository
{
    int CreateOrder(Order order);
    void AddOrderItem(OrderItem item);
    Order GetOrderById(int id);
    List<Order> GetUserOrders(int userId);
    List<Order> GetAllOrders();
    List<Order> GetPendingOrders();
    void UpdateOrderStatus(int orderId, string status);
}
```

## ?? Utilisation de SQLite

### Connexion
```csharp
using (var connection = DatabaseManager.GetConnection())
{
    connection.Open();
    // Vos requêtes ici
}
```

### Exemple de requête
```csharp
var command = new SQLiteCommand("SELECT * FROM Users WHERE Id = @Id", connection);
command.Parameters.AddWithValue("@Id", userId);
```

## ? Checklist
- [ ] UserRepository créé
- [ ] ProductRepository créé
- [ ] CartRepository créé
- [ ] OrderRepository créé
- [ ] Toutes les méthodes implémentées
- [ ] Gestion des erreurs ajoutée
- [ ] Tests effectués

## ?? Contact
Pour toute question, contactez le chef de projet.
