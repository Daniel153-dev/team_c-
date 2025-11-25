# ??? STRUCTURE DU PROJET - APPLICATION E-COMMERCE

## ?? ARBORESCENCE COMPLÈTE

```
Nithadiene/
?
??? ?? Forms/                          [MEMBRE 1 - Interface Utilisateur]
?   ??? LoginForm.cs
?   ??? LoginForm.Designer.cs
?   ??? RegisterForm.cs
?   ??? MainForm.cs                    [Page boutique client]
?   ??? CartForm.cs                    [Panier]
?   ??? CheckoutForm.cs                [Paiement]
?   ??? OrderHistoryForm.cs            [Historique commandes]
?   ??? ProductManagementForm.cs       [Dashboard Admin]
?   ??? ProductManagementForm.Designer.cs
?
??? ?? Models/                         [MEMBRE 2 - Modèles de données]
?   ??? Models.cs
?       ??? User
?       ??? Product
?       ??? Order
?       ??? OrderItem
?       ??? CartItem
?
??? ?? Repositories/                   [MEMBRE 3 - Accès données]
?   ??? UserRepository.cs
?   ??? ProductRepository.cs
?   ??? CartRepository.cs
?   ??? OrderRepository.cs
?
??? ?? Services/                       [MEMBRE 4 - Logique métier]
?   ??? AuthenticationService.cs
?   ??? OrderService.cs
?
??? ?? Data/                           [MEMBRE 5 - Base de données]
?   ??? schema.sql
?   ??? init-db.sql
?   ??? NithadieneDB.db
?
??? ?? Properties/                     [MEMBRE 6 - Configuration]
?   ??? AssemblyInfo.cs
?   ??? Resources.resx
?   ??? Resources.Designer.cs
?   ??? Settings.settings
?   ??? Settings.Designer.cs
?
??? ?? DatabaseManager.cs              [Gestionnaire DB]
??? ?? ServiceProvider.cs              [Injection dépendances]
??? ?? Program.cs                      [Point d'entrée]
??? ?? App.config                      [Configuration]
??? ?? Nithadiene.csproj              [Fichier projet]
??? ?? packages.config                 [Packages NuGet]
??? ?? .gitignore                      [Fichiers à ignorer]
??? ?? README.md                       [Documentation]
```

---

## ?? RÉPARTITION DES TÂCHES PAR MEMBRE

### ?? MEMBRE 1 - INTERFACES UTILISATEUR (Forms/)
**Responsabilité** : Toutes les pages/fenêtres de l'application
- LoginForm + RegisterForm
- MainForm (Boutique client)
- CartForm + CheckoutForm
- OrderHistoryForm
- ProductManagementForm (Admin)

### ?? MEMBRE 2 - MODÈLES DE DONNÉES (Models/)
**Responsabilité** : Structure des données
- User (Utilisateur)
- Product (Produit)
- Order (Commande)
- OrderItem (Ligne de commande)
- CartItem (Article panier)

### ?? MEMBRE 3 - REPOSITORIES (Repositories/)
**Responsabilité** : Accès à la base de données
- UserRepository : CRUD utilisateurs
- ProductRepository : CRUD produits
- CartRepository : Gestion panier
- OrderRepository : Gestion commandes

### ?? MEMBRE 4 - SERVICES (Services/)
**Responsabilité** : Logique métier
- AuthenticationService : Connexion/Déconnexion
- OrderService : Création commandes, gestion stock

### ?? MEMBRE 5 - BASE DE DONNÉES (Data/)
**Responsabilité** : Structure et initialisation DB
- schema.sql : Structure tables
- init-db.sql : Données initiales
- Migration scripts

### ?? MEMBRE 6 - CONFIGURATION (Properties/ + Config)
**Responsabilité** : Configuration application
- App.config
- AssemblyInfo
- Resources
- Settings

---

## ?? GUIDE DE CONTRIBUTION

### ?? CLONER LE PROJET
```bash
git clone https://github.com/Daniel153-dev/team_c-.git
cd team_c-
```

### ?? WORKFLOW GIT

#### 1. Créer une branche par fonctionnalité
```bash
git checkout -b feature/nom-fonctionnalite
```

#### 2. Faire vos modifications
```bash
# Travaillez uniquement dans VOTRE dossier assigné
```

#### 3. Commiter vos changements
```bash
git add .
git commit -m "Description claire des modifications"
```

#### 4. Pousser vers GitHub
```bash
git push origin feature/nom-fonctionnalite
```

#### 5. Créer une Pull Request
- Allez sur GitHub
- Créez une Pull Request
- Attendez la validation

---

## ?? STRUCTURE DES DOSSIERS À CRÉER

Chaque membre doit créer son dossier avec un fichier README.md :

### MEMBRE 1 - Forms/README.md
```markdown
# Forms - Interfaces Utilisateur
Responsable: [Nom]
Description: Toutes les fenêtres de l'application
```

### MEMBRE 2 - Models/README.md
```markdown
# Models - Modèles de données
Responsable: [Nom]
Description: Classes représentant les entités métier
```

### MEMBRE 3 - Repositories/README.md
```markdown
# Repositories - Accès aux données
Responsable: [Nom]
Description: Interaction avec la base de données SQLite
```

### MEMBRE 4 - Services/README.md
```markdown
# Services - Logique métier
Responsable: [Nom]
Description: Règles métier et orchestration
```

### MEMBRE 5 - Data/README.md
```markdown
# Data - Base de données
Responsable: [Nom]
Description: Scripts SQL et configuration DB
```

### MEMBRE 6 - Properties/README.md
```markdown
# Configuration
Responsable: [Nom]
Description: Configuration et ressources application
```

---

## ?? RÈGLES IMPORTANTES

### ? À FAIRE
- ? Travailler UNIQUEMENT dans votre dossier assigné
- ? Créer des branches pour chaque fonctionnalité
- ? Commiter régulièrement avec messages clairs
- ? Tester votre code avant de pousser
- ? Documenter vos fonctions
- ? Communiquer avec l'équipe

### ? À NE PAS FAIRE
- ? Modifier les fichiers d'autres membres
- ? Pousser directement sur `main`
- ? Commiter des fichiers générés (bin/, obj/)
- ? Ignorer les conflits de merge
- ? Travailler sans synchronisation

---

## ?? PALETTE DE COULEURS

```csharp
// Bleu marine foncé - Headers
Color.FromArgb(0, 31, 64)

// Bleu primaire - Boutons
Color.FromArgb(33, 96, 158)

// Jaune accent - Accents
Color.FromArgb(254, 202, 47)

// Fond clair
Color.FromArgb(249, 249, 249)

// Texte
Color.FromArgb(51, 51, 51)
```

---

## ?? COMMUNICATION

### Réunions
- **Daily Standup** : Tous les jours 9h
- **Review** : Vendredi après-midi
- **Planning** : Lundi matin

### Outils
- **GitHub Issues** : Gestion des tâches
- **Pull Requests** : Revue de code
- **Wiki** : Documentation

---

## ?? CHECKLIST DE DÉMARRAGE

- [ ] Cloner le dépôt
- [ ] Créer votre dossier + README.md
- [ ] Créer votre branche de travail
- [ ] Lire la documentation complète
- [ ] Configurer votre environnement
- [ ] Faire votre première Pull Request

---

## ?? RESSOURCES

- [GitHub Flow](https://guides.github.com/introduction/flow/)
- [C# Coding Standards](https://docs.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions)
- [WinForms Documentation](https://docs.microsoft.com/en-us/dotnet/desktop/winforms/)
- [SQLite Documentation](https://www.sqlite.org/docs.html)

---

**Dernière mise à jour** : 2024
**Version** : 1.0.0
