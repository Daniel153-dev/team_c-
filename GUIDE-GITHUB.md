# ?? GUIDE GITHUB - TEAM C

## ?? INFORMATIONS DU DÉPÔT

- **URL** : https://github.com/Daniel153-dev/team_c-
- **Token** : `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`
- **Branche principale** : `main`

---

## ?? PREMIÈRE CONFIGURATION

### 1?? Cloner le dépôt
```bash
cd C:\NITHADIENE\COUR ECOLE\TD C#
git clone https://github.com/Daniel153-dev/team_c-.git
cd team_c-
```

### 2?? Configurer Git (une seule fois)
```bash
git config --global user.name "Votre Nom"
git config --global user.email "votre.email@example.com"
```

### 3?? Configurer l'authentification
```bash
# Utiliser le token comme mot de passe
git config --global credential.helper store
```

---

## ?? WORKFLOW PAR MEMBRE

### MEMBRE 1 - Forms
```bash
# Créer votre branche
git checkout -b feature/forms

# Travailler dans Forms/
# ... créer vos fichiers ...

# Ajouter et commiter
git add Forms/
git commit -m "feat: ajout interfaces utilisateur"

# Pousser
git push origin feature/forms
```

### MEMBRE 2 - Models
```bash
git checkout -b feature/models
# Travailler dans Models/
git add Models/
git commit -m "feat: ajout modèles de données"
git push origin feature/models
```

### MEMBRE 3 - Repositories
```bash
git checkout -b feature/repositories
# Travailler dans Repositories/
git add Repositories/
git commit -m "feat: ajout repositories"
git push origin feature/repositories
```

### MEMBRE 4 - Services
```bash
git checkout -b feature/services
# Travailler dans Services/
git add Services/
git commit -m "feat: ajout services métier"
git push origin feature/services
```

### MEMBRE 5 - Data
```bash
git checkout -b feature/database
# Travailler dans Data/
git add Data/
git commit -m "feat: ajout scripts SQL"
git push origin feature/database
```

### MEMBRE 6 - Configuration
```bash
git checkout -b feature/config
# Travailler dans Properties/ et fichiers config
git add Properties/ App.config packages.config
git commit -m "feat: ajout configuration"
git push origin feature/config
```

---

## ?? COMMANDES ESSENTIELLES

### Vérifier l'état
```bash
git status
```

### Voir les modifications
```bash
git diff
```

### Ajouter des fichiers
```bash
git add .                    # Tout ajouter
git add Forms/               # Ajouter un dossier
git add LoginForm.cs         # Ajouter un fichier
```

### Commiter
```bash
git commit -m "message clair et descriptif"
```

### Pousser vers GitHub
```bash
git push origin nom-de-votre-branche
```

### Récupérer les mises à jour
```bash
git pull origin main
```

### Créer une branche
```bash
git checkout -b nouvelle-branche
```

### Changer de branche
```bash
git checkout nom-branche
```

### Lister les branches
```bash
git branch
```

---

## ?? CONVENTIONS DE COMMIT

### Format
```
type: description courte

Description détaillée (optionnel)
```

### Types
- `feat` : Nouvelle fonctionnalité
- `fix` : Correction de bug
- `docs` : Documentation
- `style` : Formatage, style
- `refactor` : Refactoring
- `test` : Ajout de tests
- `chore` : Tâches diverses

### Exemples
```bash
git commit -m "feat: ajout formulaire de connexion"
git commit -m "fix: correction bug panier vide"
git commit -m "docs: mise à jour README"
git commit -m "style: application palette de couleurs"
```

---

## ?? WORKFLOW COMPLET

### 1. Créer une branche pour votre tâche
```bash
git checkout -b feature/ma-fonctionnalite
```

### 2. Faire vos modifications
- Créer/modifier vos fichiers
- Tester votre code

### 3. Vérifier ce qui a changé
```bash
git status
git diff
```

### 4. Ajouter les fichiers modifiés
```bash
git add .
```

### 5. Commiter avec un message clair
```bash
git commit -m "feat: description de ce qui a été fait"
```

### 6. Pousser vers GitHub
```bash
git push origin feature/ma-fonctionnalite
```

### 7. Créer une Pull Request sur GitHub
- Aller sur https://github.com/Daniel153-dev/team_c-
- Cliquer sur "Pull Requests"
- Cliquer sur "New Pull Request"
- Sélectionner votre branche
- Ajouter une description
- Demander une revue

---

## ?? GESTION DES CONFLITS

### Si vous avez des conflits lors du pull
```bash
# Récupérer les dernières modifications
git pull origin main

# Ouvrir les fichiers en conflit
# Chercher les marqueurs <<<<<<<, =======, >>>>>>>
# Résoudre manuellement les conflits

# Ajouter les fichiers résolus
git add .

# Commiter
git commit -m "fix: résolution conflits"

# Pousser
git push origin votre-branche
```

---

## ??? BONNES PRATIQUES

### ? À FAIRE
- ? Commiter souvent avec des messages clairs
- ? Tirer (pull) avant de pousser (push)
- ? Tester avant de pousser
- ? Travailler sur des branches séparées
- ? Faire des Pull Requests pour merge
- ? Documenter vos modifications

### ? À ÉVITER
- ? Pousser du code qui ne compile pas
- ? Commiter des fichiers bin/, obj/, .vs/
- ? Travailler directement sur `main`
- ? Pousser des mots de passe ou tokens
- ? Faire de gros commits avec plein de fichiers
- ? Ignorer les conflits

---

## ?? SÉCURITÉ

### Ne JAMAIS pousser
- ? Mots de passe
- ? Tokens d'API
- ? Clés privées
- ? Fichiers .db (base de données)
- ? Fichiers de configuration locaux

### Vérifier avant de pousser
```bash
git diff --cached
```

---

## ?? COMMANDES D'URGENCE

### Annuler le dernier commit (avant push)
```bash
git reset --soft HEAD~1
```

### Annuler toutes les modifications locales
```bash
git reset --hard HEAD
```

### Supprimer les fichiers non suivis
```bash
git clean -fd
```

### Voir l'historique
```bash
git log --oneline
```

---

## ?? AIDE

### En cas de problème
1. **Ne paniquez pas !**
2. Faites `git status` pour voir l'état
3. Demandez de l'aide à l'équipe
4. Consultez la documentation Git

### Ressources
- [Git Documentation](https://git-scm.com/doc)
- [GitHub Guides](https://guides.github.com/)
- [Git Cheat Sheet](https://education.github.com/git-cheat-sheet-education.pdf)

---

**Dernière mise à jour** : 2024
**Version** : 1.0.0
