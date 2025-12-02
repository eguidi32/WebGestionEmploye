# WebGestionEmploye

Application web ASP.NET Core MVC pour la gestion des employés et départements.

## 📋 Fonctionnalités

- **Dashboard dynamique** avec statistiques en temps réel
- **Gestion des départements** avec pagination (5 par page)
- **Gestion des employés** avec:
  - Upload de photos
  - Recherche et filtres avancés
  - Pagination (10 par page)
  - Archivage/Activation
  - CRUD complet

## 🛠️ Technologies utilisées

- **Framework**: ASP.NET Core 9.0 MVC
- **Base de données**: MySQL 8.0
- **ORM**: Entity Framework Core
- **Frontend**: Bootstrap 5 + Bootstrap Icons
- **Architecture**: Repository Pattern avec Services

## 📦 Installation

### Prérequis

- .NET 9.0 SDK
- MySQL Server 8.0+
- Visual Studio 2022 ou VS Code

### Configuration

1. Cloner le repository
```bash
git clone https://github.com/VOTRE_USERNAME/WebGestionEmploye.git
cd WebGestionEmploye
```

2. Configurer la connexion MySQL dans `appsettings.json`
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=GesEmpDB;User=root;Password=VOTRE_MOT_DE_PASSE;"
  }
}
```

3. Appliquer les migrations
```bash
cd WebGestionEmploye
dotnet ef database update
```

4. Lancer l'application
```bash
dotnet run
```

## 🗂️ Structure du projet

```
WebGestionEmploye/
├── Controllers/        # Contrôleurs MVC
├── Data/              # DbContext et configuration
├── Migrations/        # Migrations EF Core
├── Models/            # Modèles de données
├── Services/          # Services métier
│   ├── Impl/         # Implémentations
│   └── Interfaces/
├── ViewModels/        # ViewModels
├── Views/             # Vues Razor
│   ├── Dashboard/
│   ├── Departement/
│   ├── Employe/
│   └── Shared/
└── wwwroot/           # Fichiers statiques
    ├── css/
    ├── js/
    └── uploads/       # Photos uploadées
```

## 🚀 Fonctionnalités détaillées

### Dashboard
- Affichage des statistiques (total/actifs)
- Listes paginées des départements et employés récents
- Pagination indépendante pour chaque liste

### Gestion Employés
- Création avec upload de photo
- Modification avec remplacement de photo
- Archivage/Activation
- Recherche multi-critères (numéro, nom, téléphone)
- Filtrage par département et statut
- Pagination avec 10 employés par page

### Gestion Départements
- Ajout rapide de départements
- Liste paginée (5 par page)
- Modification des départements

## 📸 Upload de photos

Les photos sont stockées dans `wwwroot/uploads/photos/`
- Formats acceptés: JPG, JPEG, PNG, GIF
- Noms uniques avec GUID
- Prévisualisation en temps réel

## 🔒 Sécurité

- Validation des types de fichiers uploadés
- Anti-forgery tokens sur tous les formulaires
- Validation des modèles côté serveur

## 👤 Auteur

Créé avec ❤️ en utilisant ASP.NET Core

## 📝 License

Ce projet est sous licence MIT.
