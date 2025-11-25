# ?? Services - Logique métier

**Responsable** : MEMBRE 4

## ?? Description
Ce dossier contient les services qui implémentent la logique métier de l'application.

## ?? Fichiers à créer

### 1?? AuthenticationService.cs

**Fonctions à implémenter :**
```csharp
public interface IAuthenticationService
{
    bool Login(string username, string password);
    void Logout();
    bool Register(User user);
    bool IsAuthenticated { get; }
    User CurrentUser { get; }
    bool ChangePassword(int userId, string oldPassword, string newPassword);
}
```

**Responsabilités :**
- Authentification des utilisateurs
- Gestion des sessions
- Hachage des mots de passe
- Validation des credentials

### 2?? OrderService.cs

**Fonctions à implémenter :**
```csharp
public interface IOrderService
{
    Order CreateOrder(int userId, List<CartItem> cartItems);
    int CreateOrderFromCart(int userId);
    List<Order> GetUserOrders(int userId);
    List<Order> GetAllOrders();
    List<Order> GetPendingOrders();
    void CompleteOrder(int orderId);
    void CancelOrder(int orderId);
    Order GetOrderById(int orderId);
}
```

**Responsabilités :**
- Création des commandes
- Gestion du stock
- Validation des commandes
- Mise à jour des statuts

## ?? Sécurité

### Hachage des mots de passe
```csharp
using System.Security.Cryptography;
using System.Text;

public static string HashPassword(string password)
{
    using (var sha256 = SHA256.Create())
    {
        var bytes = Encoding.UTF8.GetBytes(password);
        var hash = sha256.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }
}
```

## ?? Règles métier

### Création de commande
1. Vérifier que le panier n'est pas vide
2. Vérifier le stock pour chaque produit
3. Calculer le total
4. Créer la commande
5. Déduire le stock
6. Vider le panier

### Annulation de commande
1. Vérifier le statut (Pending uniquement)
2. Restaurer le stock
3. Mettre à jour le statut

## ? Checklist
- [ ] AuthenticationService créé
- [ ] OrderService créé
- [ ] Hachage des mots de passe implémenté
- [ ] Validation des règles métier
- [ ] Gestion des erreurs
- [ ] Tests effectués

## ?? Contact
Pour toute question, contactez le chef de projet.
