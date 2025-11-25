# ?? Properties - Configuration

**Responsable** : MEMBRE 6

## ?? Description
Ce dossier contient tous les fichiers de configuration de l'application.

## ?? Fichiers à gérer

### 1?? AssemblyInfo.cs
Configuration de l'assembly (version, copyright, etc.)

```csharp
[assembly: AssemblyTitle("Nithadiene")]
[assembly: AssemblyDescription("Application E-Commerce")]
[assembly: AssemblyCompany("Team C")]
[assembly: AssemblyProduct("Nithadiene")]
[assembly: AssemblyCopyright("Copyright © 2024")]
[assembly: AssemblyVersion("1.0.0.0")]
```

### 2?? Resources.resx + Resources.Designer.cs
Gestion des ressources (images, textes, etc.)

### 3?? Settings.settings + Settings.Designer.cs
Paramètres de l'application

### 4?? App.config (racine du projet)
Configuration globale

```xml
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <connectionStrings>
    <add name="NithadieneDB" 
         connectionString="Data Source=Data\NithadieneDB.db;Version=3;" 
         providerName="System.Data.SQLite"/>
  </connectionStrings>
  
  <appSettings>
    <add key="AppName" value="Nithadiene E-Commerce"/>
    <add key="Version" value="1.0.0"/>
    <add key="MinPasswordLength" value="6"/>
    <add key="SessionTimeout" value="30"/>
  </appSettings>
  
  <startup>
    <supportedRuntime version="v4.0" sku=".NETFramework,Version=v4.8"/>
  </startup>
</configuration>
```

## ?? Fichiers de configuration supplémentaires

### packages.config
```xml
<?xml version="1.0" encoding="utf-8"?>
<packages>
  <package id="System.Data.SQLite.Core" version="1.0.118.0" targetFramework="net48" />
</packages>
```

### .env (optionnel)
```
DB_PATH=Data\NithadieneDB.db
ADMIN_USERNAME=admin
ADMIN_DEFAULT_PASSWORD=admin123
```

## ?? Paramètres importants

### Base de données
- Chemin : `Data\NithadieneDB.db`
- Provider : System.Data.SQLite

### Sécurité
- Longueur minimale mot de passe : 6 caractères
- Timeout session : 30 minutes

### Application
- Framework : .NET 4.8
- Version : 1.0.0

## ? Checklist
- [ ] AssemblyInfo.cs configuré
- [ ] Resources.resx créé
- [ ] Settings.settings créé
- [ ] App.config configuré
- [ ] packages.config créé
- [ ] .env créé (optionnel)
- [ ] Tests de configuration effectués

## ?? Sécurité

### Ne JAMAIS commit
- Mots de passe réels
- Tokens d'API
- Clés privées
- Données sensibles

### Utiliser .gitignore
```
.env
*.db
bin/
obj/
```

## ?? Contact
Pour toute question, contactez le chef de projet.
