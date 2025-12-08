# Guide de développement pas à pas - GameStore API

## Introduction

Ce guide vous accompagne dans la construction complète d'une REST API professionnelle. Chaque étape est expliquée en détail avec le "pourquoi" et le "comment".

---

## Phase 1 : Structure de base ✅

### Étape 1.1 : Comprendre Program.cs

**Fichier** : [Program.cs](GameStore.Api/Program.cs)

**Code actuel** :
```csharp
var builder = WebApplication.CreateBuilder(args);
```

**Explication** :
- `WebApplication.CreateBuilder(args)` crée le point de départ de votre app
- Il configure automatiquement :
  - Le serveur web (Kestrel)
  - La configuration (appsettings.json, variables d'environnement)
  - Le logging (journalisation)

**Exercice** : Lancez l'application avec `dotnet run` et visitez http://localhost:5000

---

## Phase 2 : Créer les Models

### Étape 2.1 : Créer le dossier Models

**Action** : Créer le dossier `Models/` dans `GameStore.Api/`

### Étape 2.2 : Créer le model Game

**Fichier à créer** : `GameStore.Api/Models/Game.cs`

```csharp
namespace GameStore.Api.Models;

public class Game
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Genre { get; set; }
    public decimal Price { get; set; }
    public DateOnly ReleaseDate { get; set; }
    public string? ImageUri { get; set; }
}
```

**Explication ligne par ligne** :

1. **`namespace GameStore.Api.Models;`**
   - Organisation du code par "espaces de noms"
   - Convention : `<NomProjet>.<Dossier>`

2. **`public class Game`**
   - `public` : Accessible partout
   - `class` : Type référence (stocké sur le heap)

3. **`public int Id { get; set; }`**
   - Propriété auto-implémentée (pas besoin de champ privé)
   - `{ get; set; }` : Permet de lire et écrire la valeur
   - Convention : L'ID est toujours un `int` ou `Guid`

4. **`public required string Name { get; set; }`**
   - `required` (C# 11) : DOIT être initialisé lors de la création
   - Évite les `null` non souhaités
   - Alternative : `public string Name { get; set; } = "";`

5. **`public string? Genre { get; set; }`**
   - Le `?` indique que c'est **nullable** (peut être `null`)
   - Sans `?`, le compilateur avertit si `null` est possible

6. **`public decimal Price { get; set; }`**
   - `decimal` pour l'argent (plus précis que `float` ou `double`)
   - Évite les erreurs d'arrondi : 0.1 + 0.2 = 0.3 (avec decimal)

7. **`public DateOnly ReleaseDate { get; set; }`**
   - `DateOnly` (C# 10) : Seulement la date, pas l'heure
   - Alternative : `DateTime`, mais moins précis sémantiquement

8. **`public string? ImageUri { get; set; }`**
   - URI = Uniform Resource Identifier (URL ou chemin)
   - Nullable car pas toujours fourni

**Pourquoi ce model ?**
- Représente une entité métier (un jeu vidéo)
- Sera mappé à une table en base de données
- Contient TOUTES les propriétés (même celles non exposées en API)

---

## Phase 3 : Créer les DTOs

### Étape 3.1 : Pourquoi des DTOs ?

**Problème** : Si on expose directement `Game`, on expose tout (y compris les données internes).

**Solution** : Créer des DTOs spécifiques pour chaque opération.

### Étape 3.2 : DTO pour la liste et les détails

**Fichier à créer** : `GameStore.Api/Dtos/GameDto.cs`

```csharp
namespace GameStore.Api.Dtos;

public record class GameDto(
    int Id,
    string Name,
    string Genre,
    decimal Price,
    DateOnly ReleaseDate,
    string ImageUri
);
```

**Explication** :

1. **`public record class GameDto`**
   - `record` : Type immuable par défaut (bonnes pratiques)
   - Génère automatiquement `Equals`, `GetHashCode`, `ToString`
   - Parfait pour les DTOs (données en lecture seule)

2. **Syntaxe de record positional**
   - Plus concis que les propriétés classiques
   - Équivalent à :
   ```csharp
   public record class GameDto
   {
       public int Id { get; init; }
       public string Name { get; init; }
       // ...
   }
   ```

3. **Différence avec `Game`**
   - Pas de `required` (c'est immutable de toute façon)
   - Pas de `?` sur `Genre` et `ImageUri` (on retournera toujours une valeur, même vide)

**Quand l'utiliser** :
- GET `/games` → Liste de `GameDto`
- GET `/games/{id}` → Un seul `GameDto`

### Étape 3.3 : DTO pour créer un jeu

**Fichier à créer** : `GameStore.Api/Dtos/CreateGameDto.cs`

```csharp
using System.ComponentModel.DataAnnotations;

namespace GameStore.Api.Dtos;

public record class CreateGameDto(
    [Required][StringLength(100)] string Name,
    [Required][StringLength(50)] string Genre,
    [Range(1, 200)] decimal Price,
    DateOnly ReleaseDate,
    [Url][StringLength(200)] string ImageUri
);
```

**Explication** :

1. **Pas d'`Id`**
   - L'ID est généré automatiquement, pas fourni par le client
   - Sécurité : Empêche le client de choisir l'ID

2. **Data Annotations (Attributs de validation)**
   - `[Required]` : Obligatoire (pas de `null` ou chaîne vide)
   - `[StringLength(100)]` : Maximum 100 caractères
   - `[Range(1, 200)]` : Entre 1 et 200 (prix cohérent)
   - `[Url]` : Doit être une URL valide
   - Ces validations s'exécutent AVANT le code métier

3. **Pourquoi un DTO séparé ?**
   - Règles de validation différentes de `Game`
   - On ne peut pas créer avec un `Id` existant
   - Séparation des préoccupations

**Quand l'utiliser** :
- POST `/games` → Body = `CreateGameDto`

### Étape 3.4 : DTO pour modifier un jeu

**Fichier à créer** : `GameStore.Api/Dtos/UpdateGameDto.cs`

```csharp
using System.ComponentModel.DataAnnotations;

namespace GameStore.Api.Dtos;

public record class UpdateGameDto(
    [Required][StringLength(100)] string Name,
    [Required][StringLength(50)] string Genre,
    [Range(1, 200)] decimal Price,
    DateOnly ReleaseDate,
    [Url][StringLength(200)] string ImageUri
);
```

**Explication** :

1. **Presque identique à `CreateGameDto`**
   - Même validation
   - Même champs
   - Mais utilisé dans un contexte différent (PUT vs POST)

2. **Pourquoi séparer de `CreateGameDto` ?**
   - Plus tard, on pourrait avoir des règles différentes
   - PUT pourrait accepter des mises à jour partielles (PATCH)
   - Principe de responsabilité unique

**Quand l'utiliser** :
- PUT `/games/{id}` → Body = `UpdateGameDto`

---

## Phase 4 : Créer les Endpoints

### Étape 4.1 : Créer le dossier Endpoints

**Action** : Créer le dossier `Endpoints/` dans `GameStore.Api/`

### Étape 4.2 : Extension Methods pour organiser les endpoints

**Fichier à créer** : `GameStore.Api/Endpoints/GamesEndpoints.cs`

```csharp
using GameStore.Api.Dtos;
using GameStore.Api.Models;

namespace GameStore.Api.Endpoints;

public static class GamesEndpoints
{
    const string GetGameEndpointName = "GetGame";

    // Liste temporaire en mémoire (sera remplacée par une DB)
    private static readonly List<Game> games = new()
    {
        new Game
        {
            Id = 1,
            Name = "The Legend of Zelda: Breath of the Wild",
            Genre = "Adventure",
            Price = 59.99M,
            ReleaseDate = new DateOnly(2017, 3, 3),
            ImageUri = "https://example.com/zelda.jpg"
        },
        new Game
        {
            Id = 2,
            Name = "Super Mario Odyssey",
            Genre = "Platform",
            Price = 49.99M,
            ReleaseDate = new DateOnly(2017, 10, 27),
            ImageUri = "https://example.com/mario.jpg"
        }
    };

    public static RouteGroupBuilder MapGamesEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/games");

        // GET /games - Liste tous les jeux
        group.MapGet("/", () =>
            games.Select(game => new GameDto(
                game.Id,
                game.Name,
                game.Genre ?? "",
                game.Price,
                game.ReleaseDate,
                game.ImageUri ?? ""
            )));

        // GET /games/{id} - Récupère un jeu par ID
        group.MapGet("/{id}", (int id) =>
        {
            Game? game = games.Find(g => g.Id == id);

            return game is not null
                ? Results.Ok(new GameDto(
                    game.Id,
                    game.Name,
                    game.Genre ?? "",
                    game.Price,
                    game.ReleaseDate,
                    game.ImageUri ?? ""))
                : Results.NotFound();
        })
        .WithName(GetGameEndpointName);

        // POST /games - Crée un nouveau jeu
        group.MapPost("/", (CreateGameDto newGame) =>
        {
            Game game = new()
            {
                Id = games.Count + 1,
                Name = newGame.Name,
                Genre = newGame.Genre,
                Price = newGame.Price,
                ReleaseDate = newGame.ReleaseDate,
                ImageUri = newGame.ImageUri
            };

            games.Add(game);

            GameDto gameDto = new(
                game.Id,
                game.Name,
                game.Genre,
                game.Price,
                game.ReleaseDate,
                game.ImageUri
            );

            return Results.CreatedAtRoute(
                GetGameEndpointName,
                new { id = game.Id },
                gameDto);
        });

        // PUT /games/{id} - Met à jour un jeu
        group.MapPut("/{id}", (int id, UpdateGameDto updatedGame) =>
        {
            var index = games.FindIndex(g => g.Id == id);

            if (index == -1)
            {
                return Results.NotFound();
            }

            games[index] = new Game
            {
                Id = id,
                Name = updatedGame.Name,
                Genre = updatedGame.Genre,
                Price = updatedGame.Price,
                ReleaseDate = updatedGame.ReleaseDate,
                ImageUri = updatedGame.ImageUri
            };

            return Results.NoContent();
        });

        // DELETE /games/{id} - Supprime un jeu
        group.MapDelete("/{id}", (int id) =>
        {
            games.RemoveAll(g => g.Id == id);
            return Results.NoContent();
        });

        return group;
    }
}
```

**Explication détaillée** :

### 1. Structure de classe statique
```csharp
public static class GamesEndpoints
```
- `static` : Pas besoin d'instancier, juste appeler les méthodes
- Convention pour les extensions methods

### 2. Constante pour le nom d'endpoint
```csharp
const string GetGameEndpointName = "GetGame";
```
- Utilisé pour générer l'URL dans `CreatedAtRoute`
- Évite les "magic strings" en dur

### 3. Liste temporaire
```csharp
private static readonly List<Game> games = new()
```
- `private` : Pas accessible hors de la classe
- `static` : Partagée entre toutes les requêtes
- `readonly` : Ne peut pas être réassignée
- **ATTENTION** : En production, utiliser une vraie DB !

### 4. Extension Method
```csharp
public static RouteGroupBuilder MapGamesEndpoints(this WebApplication app)
```
- `this WebApplication app` : Extension de `WebApplication`
- Permet d'écrire : `app.MapGamesEndpoints()` dans `Program.cs`

### 5. Route Group
```csharp
var group = app.MapGroup("/games");
```
- Groupe tous les endpoints sous `/games`
- Évite de répéter le préfixe partout
- Peut ajouter middleware commun (auth, logging)

### 6. GET /games - Liste
```csharp
group.MapGet("/", () =>
    games.Select(game => new GameDto(...)));
```
- `Select` transforme `List<Game>` en `IEnumerable<GameDto>`
- `??` (null-coalescing) : Si `null`, utilise `""`
- Retourne automatiquement 200 OK avec JSON

### 7. GET /games/{id} - Détail
```csharp
group.MapGet("/{id}", (int id) => { ... })
```
- `{id}` est un paramètre de route
- ASP.NET bind automatiquement `int id`
- `game is not null` : Pattern matching (C# 9)
- `Results.Ok()` : 200 avec corps
- `Results.NotFound()` : 404 sans corps

### 8. Nommer un endpoint
```csharp
.WithName(GetGameEndpointName);
```
- Permet de référencer cet endpoint par nom
- Utilisé dans `CreatedAtRoute` pour générer l'URL

### 9. POST /games - Création
```csharp
group.MapPost("/", (CreateGameDto newGame) => { ... })
```
- ASP.NET désérialise automatiquement le JSON en `CreateGameDto`
- `Id = games.Count + 1` : ID auto-incrémenté (naïf, DB fera mieux)
- Object initializer : `new() { Prop = value }`

### 10. CreatedAtRoute
```csharp
return Results.CreatedAtRoute(
    GetGameEndpointName,
    new { id = game.Id },
    gameDto);
```
- Retourne **201 Created**
- Header `Location: /games/3` (URL du nouveau jeu)
- Body contient le `gameDto` créé

### 11. PUT /games/{id} - Modification
```csharp
group.MapPut("/{id}", (int id, UpdateGameDto updatedGame) => { ... })
```
- `FindIndex` : Trouve la position dans la liste
- Si non trouvé, retourne **404**
- Remplace complètement l'objet
- Retourne **204 No Content** (succès sans corps)

### 12. DELETE /games/{id} - Suppression
```csharp
group.MapDelete("/{id}", (int id) =>
{
    games.RemoveAll(g => g.Id == id);
    return Results.NoContent();
})
```
- `RemoveAll` : Supprime tous les éléments matchant le prédicat
- Retourne **204 No Content**
- Idempotent : Supprimer 2 fois = même résultat

---

### Étape 4.3 : Activer les endpoints dans Program.cs

**Fichier à modifier** : `GameStore.Api/Program.cs`

**Remplacer** :
```csharp
app.MapGet("/", () => "Welcome to GameStore API!");
```

**Par** :
```csharp
app.MapGamesEndpoints();
```

**Code complet de Program.cs** :
```csharp
using GameStore.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Enregistrer les endpoints des jeux
app.MapGamesEndpoints();

app.Run();
```

**Explication** :
1. `using GameStore.Api.Endpoints;` : Importe le namespace
2. `app.MapGamesEndpoints();` : Appelle notre extension method
3. L'ordre importe : Après `UseHttpsRedirection()`, avant `Run()`

---

## Phase 5 : Tester l'API

### Étape 5.1 : Lancer l'application

```bash
dotnet run --project GameStore.Api
```

**Sortie attendue** :
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5001
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
```

### Étape 5.2 : Tester avec curl ou Postman

#### GET /games - Liste tous les jeux
```bash
curl http://localhost:5000/games
```

**Réponse attendue** :
```json
[
  {
    "id": 1,
    "name": "The Legend of Zelda: Breath of the Wild",
    "genre": "Adventure",
    "price": 59.99,
    "releaseDate": "2017-03-03",
    "imageUri": "https://example.com/zelda.jpg"
  },
  {
    "id": 2,
    "name": "Super Mario Odyssey",
    "genre": "Platform",
    "price": 49.99,
    "releaseDate": "2017-10-27",
    "imageUri": "https://example.com/mario.jpg"
  }
]
```

#### GET /games/1 - Récupère un jeu
```bash
curl http://localhost:5000/games/1
```

#### POST /games - Crée un jeu
```bash
curl -X POST http://localhost:5000/games \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Elden Ring",
    "genre": "RPG",
    "price": 59.99,
    "releaseDate": "2022-02-25",
    "imageUri": "https://example.com/elden.jpg"
  }'
```

**Réponse** : 201 Created avec header `Location: /games/3`

#### PUT /games/3 - Modifie un jeu
```bash
curl -X PUT http://localhost:5000/games/3 \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Elden Ring - GOTY Edition",
    "genre": "RPG",
    "price": 69.99,
    "releaseDate": "2022-02-25",
    "imageUri": "https://example.com/elden-goty.jpg"
  }'
```

**Réponse** : 204 No Content

#### DELETE /games/3 - Supprime un jeu
```bash
curl -X DELETE http://localhost:5000/games/3
```

**Réponse** : 204 No Content

---

## Phase 6 : Ajouter la validation (Prochaine étape)

### À venir :
- Configurer la validation automatique
- Gérer les erreurs de validation
- Retourner des messages d'erreur clairs

---

## Phase 7 : Persistance avec Entity Framework Core

### À venir :
- Installer Entity Framework Core
- Créer le DbContext
- Configurer SQLite/SQL Server
- Migrations de base de données

---

## Récapitulatif de ce que vous avez appris

✅ **Structure de projet** : Models, DTOs, Endpoints séparés
✅ **HTTP Methods** : GET, POST, PUT, DELETE
✅ **Codes de statut** : 200, 201, 204, 404
✅ **DTOs** : Séparer API publique du modèle interne
✅ **Route Groups** : Organiser les endpoints
✅ **Extension Methods** : Rendre le code réutilisable
✅ **Model Binding** : ASP.NET convertit JSON automatiquement
✅ **Results Helpers** : `Results.Ok()`, `Results.NotFound()`, etc.

---

## Prochains défis

1. **Ajouter un endpoint de recherche** : `GET /games?genre=RPG`
2. **Pagination** : `GET /games?page=1&pageSize=10`
3. **Tri** : `GET /games?sortBy=price&order=desc`
4. **Validation custom** : Vérifier que le jeu n'existe pas déjà

Bon courage ! 🚀
