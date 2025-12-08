# GameStore REST API

## Vue d'ensemble

Cette API REST permet de gérer un catalogue de jeux vidéo. C'est un projet d'apprentissage pour comprendre les meilleures pratiques du développement d'API avec ASP.NET Core.

## Technologies utilisées

- **.NET 10** - Framework principal
- **ASP.NET Core Minimal APIs** - Pour créer des endpoints légers et performants
- **OpenAPI/Swagger** - Documentation automatique de l'API

## Structure du projet

```
GameStore.Api/
├── Program.cs              # Point d'entrée de l'application
├── Models/                 # Entités métier
├── Dtos/                   # Data Transfer Objects (objets de transfert)
├── Endpoints/              # Définition des routes API
├── Services/               # Logique métier
└── Data/                   # Accès aux données (à venir)
```

## Concepts clés

### Qu'est-ce qu'une REST API ?

**REST** (Representational State Transfer) est un style d'architecture pour les services web qui utilise HTTP de manière standardisée :

- **GET** - Récupérer des données
- **POST** - Créer une nouvelle ressource
- **PUT** - Modifier une ressource existante
- **DELETE** - Supprimer une ressource

### Pourquoi des DTOs ?

Les **DTOs** (Data Transfer Objects) séparent vos modèles internes de ce que vous exposez à l'extérieur :
- Sécurité : Ne pas exposer toutes les propriétés internes
- Flexibilité : Modifier la structure interne sans impacter l'API
- Validation : Contrôler exactement ce qui entre et sort

## Démarrage rapide

### Prérequis

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Un éditeur de code (VS Code, Visual Studio, Rider)

### Installation

```bash
# Cloner le projet (si applicable)
git clone <votre-repo>

# Naviguer dans le dossier
cd GameStore

# Restaurer les dépendances
dotnet restore

# Lancer l'application
dotnet run --project GameStore.Api
```

### Tester l'API

Une fois lancée, l'API sera disponible sur :
- **HTTPS** : https://localhost:5001
- **HTTP** : http://localhost:5000

Accédez à la documentation interactive OpenAPI :
- https://localhost:5001/openapi/v1.json

## Endpoints disponibles

| Méthode | Endpoint | Description |
|---------|----------|-------------|
| GET | `/` | Message de bienvenue |
| GET | `/games` | Liste tous les jeux (à venir) |
| GET | `/games/{id}` | Récupère un jeu par ID (à venir) |
| POST | `/games` | Crée un nouveau jeu (à venir) |
| PUT | `/games/{id}` | Met à jour un jeu (à venir) |
| DELETE | `/games/{id}` | Supprime un jeu (à venir) |

## Documentation complémentaire

- [NOTES.md](NOTES.md) - Concepts et bonnes pratiques expliqués
- [API-GUIDE.md](API-GUIDE.md) - Guide pas à pas du développement

## Apprentissage progressif

Ce projet est conçu pour apprendre étape par étape :

1. **Phase 1** : Comprendre la structure de base (✅ Actuel)
2. **Phase 2** : Créer les modèles et DTOs
3. **Phase 3** : Implémenter les endpoints CRUD
4. **Phase 4** : Ajouter validation et gestion d'erreurs
5. **Phase 5** : Persistance avec Entity Framework Core
6. **Phase 6** : Tests unitaires et d'intégration

## Ressources

- [Documentation ASP.NET Core](https://docs.microsoft.com/aspnet/core)
- [REST API Best Practices](https://restfulapi.net/)

---

**Note** : Ce projet évolue au fil de l'apprentissage. Consultez les commits pour voir la progression.
