# Plan d'apprentissage - GameStore API

## 🎯 Objectif

Apprendre à construire une REST API professionnelle en .NET 10 avec **une branche Git par concept**.

Chaque branche sera **fusionnée dans main** une fois le concept maîtrisé, créant ainsi une progression claire et traçable.

---

## 📚 Structure d'apprentissage

### Phase 1 : Fondations (✅ Terminé)

| Concept | Branch | Status |
|---------|--------|--------|
| Setup initial | `main` | ✅ Fait |
| Models & DTOs | `main` | ✅ Fait |
| Documentation | `main` | ✅ Fait |

---

### Phase 2 : Concepts essentiels (🔄 En cours)

#### 2.1 - Middleware
**Branch** : `feature/middleware`

**Ce que vous allez apprendre** :
- Qu'est-ce qu'un middleware ?
- Le pipeline de requêtes HTTP
- L'ordre d'exécution des middlewares
- Créer un middleware personnalisé
- Middlewares courants (CORS, Authentication, Logging)

**Exercices pratiques** :
1. Créer un middleware de logging personnalisé
2. Ajouter un middleware pour mesurer le temps de réponse
3. Gérer les exceptions avec un middleware

**Durée estimée** : 1-2h

---

#### 2.2 - Injection de dépendances (DI)
**Branch** : `feature/dependency-injection`

**Ce que vous allez apprendre** :
- Principe d'inversion de dépendances (SOLID)
- Les 3 durées de vie : Transient, Scoped, Singleton
- Créer et injecter des services
- Interfaces vs implémentations
- Tester du code avec DI

**Exercices pratiques** :
1. Créer un `IGamesService` et son implémentation
2. Injecter le service dans les endpoints
3. Comprendre les durées de vie avec des exemples

**Durée estimée** : 2-3h

---

### Phase 3 : CRUD complet (🔜 À venir)

#### 3.1 - DTOs de création/modification
**Branch** : `feature/create-update-dtos`

**Ce que vous allez créer** :
- `CreateGameDto` avec validation
- `UpdateGameDto` avec validation
- Mapping Model ↔ DTO

**Durée estimée** : 30min

---

#### 3.2 - Endpoints REST
**Branch** : `feature/rest-endpoints`

**Ce que vous allez implémenter** :
- GET `/games` - Liste tous les jeux
- GET `/games/{id}` - Détail d'un jeu
- POST `/games` - Créer un jeu
- PUT `/games/{id}` - Modifier un jeu
- DELETE `/games/{id}` - Supprimer un jeu

**Durée estimée** : 1-2h

---

#### 3.3 - Validation et gestion d'erreurs
**Branch** : `feature/validation`

**Ce que vous allez apprendre** :
- Data Annotations (`[Required]`, `[Range]`, etc.)
- Validation manuelle
- GlobalExceptionHandler
- ProblemDetails (RFC 7807)
- Messages d'erreur clairs

**Durée estimée** : 1-2h

---

### Phase 4 : Persistance des données (🔜 À venir)

#### 4.1 - Entity Framework Core + SQLite
**Branch** : `feature/entity-framework`

**Ce que vous allez apprendre** :
- Installer EF Core et SQLite
- Créer un DbContext
- Configurer les entités
- Migrations (création de tables)
- CRUD avec EF Core

**Exercices pratiques** :
1. Créer `GameStoreContext`
2. Première migration
3. Remplacer la liste en mémoire par la DB

**Durée estimée** : 2-3h

---

#### 4.2 - Repository Pattern
**Branch** : `feature/repository-pattern`

**Ce que vous allez apprendre** :
- Pourquoi séparer l'accès aux données ?
- Créer un `IRepository<T>`
- Implémenter `GamesRepository`
- Unit of Work (optionnel)

**Durée estimée** : 1-2h

---

### Phase 5 : Logging professionnel (🔜 À venir)

#### 5.1 - Serilog
**Branch** : `feature/serilog`

**Ce que vous allez apprendre** :
- Installer et configurer Serilog
- Logs structurés
- Sinks (Console, File, Seq)
- Enrichers (ajouter contexte)
- Log levels (Debug, Info, Warning, Error)

**Exercices pratiques** :
1. Remplacer le logging par défaut
2. Logger les requêtes HTTP
3. Logger les erreurs avec contexte

**Durée estimée** : 1-2h

---

### Phase 6 : Fonctionnalités avancées (🔜 À venir)

#### 6.1 - Versionning d'API
**Branch** : `feature/api-versioning`

**Ce que vous allez apprendre** :
- Pourquoi versionner une API ?
- 3 stratégies : URL, Header, Query String
- Implémenter plusieurs versions (`v1`, `v2`)
- Déprécier une version
- Documentation multi-versions

**Exemples** :
```
GET /v1/games    # Ancienne version
GET /v2/games    # Nouvelle version avec plus de champs
```

**Durée estimée** : 1-2h

---

#### 6.2 - Authentification JWT
**Branch** : `feature/jwt-authentication`

**Ce que vous allez apprendre** :
- Qu'est-ce que JWT (JSON Web Token) ?
- Structure d'un JWT (Header, Payload, Signature)
- Générer un token
- Valider un token
- Protéger des endpoints avec `[Authorize]`
- Claims et rôles

**Exercices pratiques** :
1. Endpoint `/auth/login` qui génère un JWT
2. Protéger `/games` (lecture publique)
3. Protéger POST/PUT/DELETE (admin seulement)

**Durée estimée** : 3-4h

---

### Phase 7 : Tests et qualité (🔜 Bonus)

#### 7.1 - Tests unitaires
**Branch** : `feature/unit-tests`

**Ce que vous allez apprendre** :
- xUnit framework
- Mocker avec Moq
- Tester les services
- Tester les endpoints
- Code coverage

**Durée estimée** : 2-3h

---

#### 7.2 - Tests d'intégration
**Branch** : `feature/integration-tests`

**Ce que vous allez apprendre** :
- WebApplicationFactory
- Tester l'API complète
- Base de données en mémoire
- Scénarios complets

**Durée estimée** : 2-3h

---

## 🔄 Workflow Git recommandé

### Pour chaque nouvelle fonctionnalité :

```bash
# 1. Créer une nouvelle branch depuis main
git checkout main
git pull
git checkout -b feature/nom-de-la-feature

# 2. Développer et commiter régulièrement
git add .
git commit -m "feat: description claire"

# 3. Une fois terminé et testé
git checkout main
git merge feature/nom-de-la-feature

# 4. Optionnel : Supprimer la branch
git branch -d feature/nom-de-la-feature
```

### Convention de nommage des branches

| Type | Exemple | Usage |
|------|---------|-------|
| `feature/` | `feature/middleware` | Nouvelle fonctionnalité |
| `fix/` | `fix/validation-bug` | Correction de bug |
| `docs/` | `docs/update-readme` | Documentation seulement |
| `refactor/` | `refactor/extract-service` | Refactoring sans nouvelle feature |

---

## 📖 Ordre d'apprentissage recommandé

### Pour un débutant (vous suivez ce chemin) :

1. ✅ **Fondations** (Models, DTOs) - Fait
2. 🎯 **Middleware** - Prochain
3. 🎯 **Injection de dépendances** - Essentiel
4. **DTOs complets** - Rapide
5. **Endpoints REST** - Pratique
6. **Entity Framework + SQLite** - Persistance
7. **Serilog** - Logging
8. **Validation** - Robustesse
9. **Versionning** - Évolutivité
10. **JWT** - Sécurité

---

## 🎓 Comment utiliser ce guide

### Étape par étape :

1. **Lire la section du concept** dans [NOTES.md](NOTES.md)
2. **Créer la branch Git** correspondante
3. **Suivre les exercices pratiques**
4. **Tester votre code** avec REST Client
5. **Faire un commit propre**
6. **Merger dans main** une fois maîtrisé
7. **Passer au concept suivant**

### Règles d'or :

- ✅ **Ne jamais passer au suivant** sans maîtriser le précédent
- ✅ **Tester chaque concept** avant de merger
- ✅ **Demander de l'aide** si bloqué > 30 minutes
- ✅ **Faire des commits clairs** avec messages descriptifs
- ✅ **Relire le code** avant de merger

---

## 🎯 Objectifs d'apprentissage par phase

### Phase 2 : Concepts essentiels
**Vous saurez** :
- Comment fonctionne le pipeline HTTP
- Comment organiser votre code avec l'injection de dépendances
- Écrire du code testable et maintenable

### Phase 3 : CRUD complet
**Vous saurez** :
- Créer une API REST complète
- Valider les données utilisateur
- Gérer les erreurs proprement

### Phase 4 : Persistance
**Vous saurez** :
- Connecter une base de données
- Utiliser Entity Framework Core
- Organiser l'accès aux données

### Phase 5 : Logging
**Vous saurez** :
- Logger efficacement
- Débugger en production
- Monitorer votre application

### Phase 6 : Avancé
**Vous saurez** :
- Versionner votre API
- Sécuriser avec JWT
- Gérer l'authentification/autorisation

---

## 📊 Progression

```
[████████░░░░░░░░░░░░░░░░░░░░] 20% - Fondations terminées

Prochaine étape : Middleware
```

---

## 🤝 Besoin d'aide ?

À chaque étape, vous pouvez :
1. Consulter [NOTES.md](NOTES.md) pour les explications théoriques
2. Consulter [API-GUIDE.md](API-GUIDE.md) pour les exemples de code
3. Me demander des clarifications sur un concept spécifique

---

**Bon apprentissage ! 🚀**

*Rappelez-vous : La maîtrise vient de la pratique répétée, pas de la vitesse.*
