# ?? Data - Base de données

**Responsable** : MEMBRE 5

## ?? Description
Ce dossier contient les scripts SQL pour créer et initialiser la base de données SQLite.

## ?? Fichiers à créer

### 1?? schema.sql - Structure de la base

```sql
-- Table Users
CREATE TABLE IF NOT EXISTS Users (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Username TEXT NOT NULL UNIQUE,
    Password TEXT NOT NULL,
    Email TEXT NOT NULL UNIQUE,
    Role TEXT NOT NULL DEFAULT 'Client',
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
);

-- Table Products
CREATE TABLE IF NOT EXISTS Products (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL,
    Description TEXT,
    Price REAL NOT NULL,
    StockQuantity INTEGER NOT NULL DEFAULT 0,
    Category TEXT,
    ImageUrl TEXT,
    IsActive INTEGER NOT NULL DEFAULT 1,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
);

-- Table Orders
CREATE TABLE IF NOT EXISTS Orders (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId INTEGER NOT NULL,
    TotalAmount REAL NOT NULL,
    Status TEXT NOT NULL DEFAULT 'Pending',
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);

-- Table OrderItems
CREATE TABLE IF NOT EXISTS OrderItems (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    OrderId INTEGER NOT NULL,
    ProductId INTEGER NOT NULL,
    Quantity INTEGER NOT NULL,
    UnitPrice REAL NOT NULL,
    FOREIGN KEY (OrderId) REFERENCES Orders(Id),
    FOREIGN KEY (ProductId) REFERENCES Products(Id)
);

-- Table CartItems
CREATE TABLE IF NOT EXISTS CartItems (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId INTEGER NOT NULL,
    ProductId INTEGER NOT NULL,
    Quantity INTEGER NOT NULL DEFAULT 1,
    AddedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (UserId) REFERENCES Users(Id),
    FOREIGN KEY (ProductId) REFERENCES Products(Id)
);

-- Index pour améliorer les performances
CREATE INDEX IF NOT EXISTS idx_orders_userid ON Orders(UserId);
CREATE INDEX IF NOT EXISTS idx_orderitems_orderid ON OrderItems(OrderId);
CREATE INDEX IF NOT EXISTS idx_cartitems_userid ON CartItems(UserId);
CREATE INDEX IF NOT EXISTS idx_products_category ON Products(Category);
CREATE INDEX IF NOT EXISTS idx_products_active ON Products(IsActive);
```

### 2?? init-db.sql - Données initiales

```sql
-- Utilisateur Admin par défaut
INSERT OR IGNORE INTO Users (Username, Password, Email, Role)
VALUES ('admin', 'admin123', 'admin@nithadiene.com', 'Admin');

-- Produits de démonstration
INSERT OR IGNORE INTO Products (Name, Description, Price, StockQuantity, Category, IsActive)
VALUES 
('Ordinateur Portable HP', 'HP ProBook 450 G8, i5, 8GB RAM', 599.99, 15, 'Informatique', 1),
('Souris Logitech', 'Souris sans fil ergonomique', 29.99, 50, 'Accessoires', 1),
('Clavier Mécanique', 'Clavier RGB rétroéclairé', 89.99, 30, 'Accessoires', 1),
('Écran Samsung 24"', 'Moniteur Full HD IPS', 189.99, 20, 'Informatique', 1),
('Webcam HD', 'Webcam 1080p avec micro', 49.99, 40, 'Accessoires', 1);
```

### 3?? README.md - Documentation

```markdown
# Base de données SQLite

## Structure
- 5 tables principales
- Relations avec clés étrangères
- Index pour optimisation

## Initialisation
1. Créer la DB avec schema.sql
2. Insérer les données avec init-db.sql

## Connexion
```csharp
DatabaseManager.GetConnection()
```

## Outils
- SQLiteStudio pour visualiser
- DB Browser for SQLite
```

## ??? Structure des tables

### Users
- Gestion des utilisateurs (Admin/Client)
- Mot de passe hashé
- Email unique

### Products
- Catalogue de produits
- Gestion du stock
- Catégories

### Orders
- Commandes des clients
- Statuts : Pending, Processing, Completed, Cancelled

### OrderItems
- Lignes de commande
- Prix unitaire au moment de l'achat

### CartItems
- Panier temporaire
- Nettoyé après commande

## ? Checklist
- [ ] schema.sql créé
- [ ] init-db.sql créé
- [ ] Tables créées correctement
- [ ] Données initiales insérées
- [ ] Index créés
- [ ] Tests de connexion effectués

## ?? Contact
Pour toute question, contactez le chef de projet.
