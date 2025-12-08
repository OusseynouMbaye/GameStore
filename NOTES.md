# Notes de cours - Bonnes pratiques REST API

## Table des matières

1. [Comprendre Program.cs](#comprendre-programcs)
2. [Architecture en couches](#architecture-en-couches)
3. [Models vs DTOs](#models-vs-dtos)
4. [Endpoints et HTTP Methods](#endpoints-et-http-methods)
5. [Codes de statut HTTP](#codes-de-statut-http)
6. [Validation des données](#validation-des-données)
7. [Gestion des erreurs](#gestion-des-erreurs)
8. [Bonnes pratiques de nommage](#bonnes-pratiques-de-nommage)

---

## Comprendre Program.cs

### Structure de base

```csharp
var builder = WebApplication.CreateBuilder(args);
```

**À quoi ça sert ?**
- Crée le "constructeur" de votre application
- Configure les services (base de données, logging, etc.)
- `args` contient les arguments de ligne de commande

### Ajouter des services

```csharp
builder.Services.AddOpenApi();
```

**À quoi ça sert ?**
- `builder.Services` : Conteneur d'injection de dépendances (DI)
- Ici on ajoute OpenAPI pour générer la documentation automatique
- Plus tard, on ajoutera d'autres services (DbContext, repositories, etc.)

**Injection de dépendances (DI) - Concept clé**
Au lieu de créer vos objets directement (`new MaClasse()`), vous les demandez au conteneur. Avantages :
- Code testable (on peut injecter des mocks)
- Gestion automatique du cycle de vie
- Moins de couplage entre les classes

### Construire l'application

```csharp
var app = builder.Build();
```

**À quoi ça sert ?**
- Construit l'application avec tous les services configurés
- Après cette ligne, on configure le pipeline de requêtes HTTP

### Pipeline de requêtes (Middleware)

```csharp
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
```

**À quoi ça sert ?**
- Chaque requête HTTP passe par une chaîne de middlewares
- `app.Environment.IsDevelopment()` : Vérifie si on est en mode développement
- `MapOpenApi()` : Active la documentation seulement en dev (pas en production)
- `UseHttpsRedirection()` : Redirige automatiquement HTTP vers HTTPS (sécurité)

**Ordre important** : Les middlewares s'exécutent dans l'ordre défini !

### Mapper les endpoints

```csharp
app.MapGet("/", () => "Welcome to GameStore API!");
```

**À quoi ça sert ?**
- Définit une route HTTP
- `MapGet` : Répond aux requêtes GET
- Premier paramètre : Le chemin (`"/"`)
- Second paramètre : La fonction qui s'exécute (peut être un lambda ou une méthode)

### Lancer l'application

```csharp
app.Run();
```

**À quoi ça sert ?**
- Démarre le serveur web
- Écoute les requêtes HTTP
- Bloque jusqu'à ce que l'app soit arrêtée (Ctrl+C)

---

## Architecture en couches

### Pourquoi séparer en couches ?

**Principe SOLID - Separation of Concerns (Séparation des responsabilités)**

Chaque partie du code doit avoir UNE seule responsabilité.

### Structure recommandée

```
GameStore.Api/
├── Program.cs              # Configuration et démarrage
├── Models/                 # Entités métier (représentent la DB)
│   └── Game.cs
├── Dtos/                   # Objets de transfert (API externe)
│   ├── GameDto.cs
│   └── CreateGameDto.cs
├── Endpoints/              # Définition des routes
│   └── GamesEndpoints.cs
├── Services/               # Logique métier
│   └── IGamesService.cs
└── Data/                   # Accès aux données
    └── GameStoreContext.cs
```

### Responsabilités de chaque couche

| Couche | Responsabilité | Exemple |
|--------|---------------|---------|
| **Models** | Représenter les données métier | `class Game { int Id; string Name; }` |
| **DTOs** | Format d'échange avec le client | `class GameDto { int Id; string Name; }` |
| **Endpoints** | Routes HTTP et validation | `app.MapGet("/games", ...)` |
| **Services** | Logique métier (règles) | Vérifier qu'un jeu n'existe pas déjà |
| **Data** | Accès base de données | Requêtes SQL via Entity Framework |

---

## Models vs DTOs

### Quelle est la différence ?

#### Model (Entité métier)

```csharp
public class Game
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public DateTime CreatedAt { get; set; }      // Interne
    public string InternalNotes { get; set; }    // Confidentiel !
    public int CreatedByUserId { get; set; }     // Ne doit pas être exposé
}
```

**Utilisé** : En interne, mappé à la base de données

#### DTO (Data Transfer Object)

```csharp
public class GameDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    // Pas de données internes/confidentielles
}
```

**Utilisé** : Pour communiquer avec le client (API)

### Pourquoi séparer ?

1. **Sécurité** : Ne pas exposer les champs sensibles
2. **Flexibilité** : Changer la DB sans casser l'API
3. **Validation** : Règles différentes pour création vs lecture
4. **Performance** : Envoyer seulement ce qui est nécessaire

### DTOs spécialisés

```csharp
// Pour la création (pas d'Id, il sera généré)
public class CreateGameDto
{
    public string Name { get; set; }
    public decimal Price { get; set; }
}

// Pour la mise à jour (tous les champs optionnels)
public class UpdateGameDto
{
    public string? Name { get; set; }
    public decimal? Price { get; set; }
}
```

---

## Endpoints et HTTP Methods

### Les 4 opérations CRUD

| Opération | HTTP Method | Endpoint | Description |
|-----------|-------------|----------|-------------|
| **Create** | POST | `/games` | Créer un nouveau jeu |
| **Read** | GET | `/games` ou `/games/{id}` | Lire un/des jeux |
| **Update** | PUT | `/games/{id}` | Modifier un jeu existant |
| **Delete** | DELETE | `/games/{id}` | Supprimer un jeu |

### Idempotence - Concept important

**Idempotent** : Si vous appelez plusieurs fois la même requête, le résultat est identique.

- **GET** : Idempotent ✅ (lire 10 fois = même résultat)
- **PUT** : Idempotent ✅ (modifier avec les mêmes données = même résultat)
- **DELETE** : Idempotent ✅ (supprimer 2 fois = toujours supprimé)
- **POST** : PAS idempotent ❌ (créer 2 fois = 2 objets différents)

### Conventions de nommage des routes

```
✅ BONNES PRATIQUES
GET    /games              # Liste (pluriel)
GET    /games/5            # Un seul (pluriel + ID)
POST   /games              # Créer
PUT    /games/5            # Modifier
DELETE /games/5            # Supprimer

❌ MAUVAISES PRATIQUES
GET    /getGames           # Pas de verbe dans l'URL
POST   /createGame         # Le HTTP method suffit
GET    /game/5             # Singulier inconsistant
```

---

## Codes de statut HTTP

### Les codes essentiels à connaître

#### 2xx - Succès

| Code | Nom | Quand l'utiliser |
|------|-----|------------------|
| **200** | OK | GET, PUT réussi |
| **201** | Created | POST réussi (ressource créée) |
| **204** | No Content | DELETE réussi (pas de contenu à retourner) |

#### 4xx - Erreurs client

| Code | Nom | Quand l'utiliser |
|------|-----|------------------|
| **400** | Bad Request | Données invalides |
| **401** | Unauthorized | Non authentifié |
| **403** | Forbidden | Authentifié mais pas autorisé |
| **404** | Not Found | Ressource introuvable |
| **409** | Conflict | Conflit (ex: email déjà utilisé) |

#### 5xx - Erreurs serveur

| Code | Nom | Quand l'utiliser |
|------|-----|------------------|
| **500** | Internal Server Error | Erreur côté serveur |
| **503** | Service Unavailable | Service temporairement indisponible |

### Exemples pratiques

```csharp
// Retourner 200 avec des données
app.MapGet("/games", () => Results.Ok(games));

// Retourner 201 avec la ressource créée
app.MapPost("/games", (Game game) =>
    Results.Created($"/games/{game.Id}", game));

// Retourner 404
app.MapGet("/games/{id}", (int id) =>
{
    var game = games.Find(g => g.Id == id);
    return game is null ? Results.NotFound() : Results.Ok(game);
});

// Retourner 204 (aucun contenu)
app.MapDelete("/games/{id}", (int id) =>
{
    games.RemoveAll(g => g.Id == id);
    return Results.NoContent();
});
```

---

## Validation des données

### Pourquoi valider ?

**Règle d'or** : Ne JAMAIS faire confiance aux données utilisateur !

### Niveaux de validation

1. **Validation de format** : Est-ce que c'est une string, un nombre ?
2. **Validation de contenu** : Est-ce vide ? Trop long ?
3. **Validation métier** : Ce jeu existe déjà ?

### Avec Data Annotations

```csharp
using System.ComponentModel.DataAnnotations;

public class CreateGameDto
{
    [Required(ErrorMessage = "Le nom est obligatoire")]
    [StringLength(100, MinimumLength = 1)]
    public string Name { get; set; }

    [Range(0, 1000, ErrorMessage = "Le prix doit être entre 0 et 1000")]
    public decimal Price { get; set; }

    [Url(ErrorMessage = "L'URL de l'image n'est pas valide")]
    public string? ImageUrl { get; set; }
}
```

### Annotations courantes

| Annotation | Usage |
|------------|-------|
| `[Required]` | Champ obligatoire |
| `[StringLength(max, MinimumLength = min)]` | Longueur de chaîne |
| `[Range(min, max)]` | Plage de nombres |
| `[EmailAddress]` | Format email |
| `[Url]` | Format URL |
| `[RegularExpression]` | Pattern regex personnalisé |

---

## Gestion des erreurs

### Principe : Fail Fast

**Fail Fast** : Détecter et retourner les erreurs le plus tôt possible

### Pattern Try-Catch

```csharp
app.MapPost("/games", async (CreateGameDto dto, GameService service) =>
{
    try
    {
        var game = await service.CreateGameAsync(dto);
        return Results.Created($"/games/{game.Id}", game);
    }
    catch (ValidationException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
    catch (Exception ex)
    {
        // Logger l'erreur (ne pas exposer les détails au client)
        return Results.Problem("Une erreur est survenue");
    }
});
```

### Format de réponse d'erreur standardisé

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "Bad Request",
  "status": 400,
  "errors": {
    "Name": ["Le nom est obligatoire"],
    "Price": ["Le prix doit être supérieur à 0"]
  }
}
```

---

## Bonnes pratiques de nommage

### C# Conventions

```csharp
// Classes, Interfaces, Méthodes : PascalCase
public class GameService { }
public interface IGameRepository { }
public void CreateGame() { }

// Variables locales, paramètres : camelCase
var gameName = "Zelda";
public void Update(int gameId) { }

// Constantes : PascalCase ou UPPER_CASE
public const int MaxGames = 100;
public const string API_VERSION = "v1";

// Propriétés : PascalCase
public string Name { get; set; }

// Champs privés : _camelCase (avec underscore)
private readonly ILogger _logger;
```

### Routes API

```
✅ BONNES : Tout en minuscules, pluriel, kebab-case si besoin
/games
/game-genres
/user-profiles

❌ MAUVAISES
/Games              # Pas de majuscule
/gameGenres         # Pas de camelCase
/game_genres        # Pas de snake_case
```

### Variables significatives

```csharp
// ✅ BON
var activeGames = games.Where(g => g.IsActive);
var totalPrice = items.Sum(i => i.Price);

// ❌ MAUVAIS
var list = games.Where(g => g.IsActive);  // "list" trop vague
var x = items.Sum(i => i.Price);          // "x" incompréhensible
```

---

## Récapitulatif des principes SOLID

| Principe | Description | Exemple |
|----------|-------------|---------|
| **S**ingle Responsibility | Une classe = une responsabilité | GameService ne gère que les jeux |
| **O**pen/Closed | Ouvert extension, fermé modification | Utiliser interfaces |
| **L**iskov Substitution | Les sous-classes doivent être substituables | Respect des contrats |
| **I**nterface Segregation | Interfaces petites et spécifiques | IReadGames vs IWriteGames |
| **D**ependency Inversion | Dépendre d'abstractions, pas de concrétions | Injecter IGameService, pas GameService |

---

## Prochaines étapes

1. ✅ Comprendre la structure de base
2. ⏭️ Créer vos premiers Models
3. ⏭️ Créer vos DTOs
4. ⏭️ Implémenter les endpoints CRUD
5. ⏭️ Ajouter la validation
6. ⏭️ Connecter une base de données

**Conseil** : Allez-y étape par étape, testez chaque fonctionnalité avant de passer à la suivante !

---

## Ressources complémentaires

- [Microsoft REST API Guidelines](https://github.com/microsoft/api-guidelines)
- [HTTP Status Codes Cheat Sheet](https://httpstatuses.com/)
- [C# Coding Conventions](https://docs.microsoft.com/dotnet/csharp/fundamentals/coding-style/coding-conventions)
