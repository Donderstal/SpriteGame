# AGENTS.md

Instructions for coding agents working on this repository.
The SpriteGame project is a editor suite and runtime for a browser-based 2D sprite RPG.
It consists out of two separate applications with a shared codebase and database.

## Stack
- Frontend: Svelte
- Backend: Asp.Net Core
- Database: Postgres
- Orchestrator: Aspire
- ORM: Entity Framework Core
- Database Migrations: EF Core Migrations
- Cache: Redis
- Containerization: Docker

## Structure
- Editor: A web application that allows user to create and edit maps, assets and animations for the game.
  - Frontend - src/editor-frontend
  - Backend - SpriteGame.Editor
- Game: A web application that allows user to play the game.
  - Frontend - src/game-frontend
  - Backend - SpriteGame.Game
- Shared Codebase:
  - SpriteGame.Application → Application layer with shared endpoints, usecases and business logic
  - SpriteGame.Domain → Domain models and entities
  - SpriteGame.Persistence → Database access and migrations

## Containerization and AppHost
Each application is containerized using Docker. 
The Dockerfiles are located in the root of each application folder.
Ignore the SpriteGame.AppHost and SpriteGame.ServiceDefaults projects, they are for local orchestration.

## Conventions
- Use Minimal APIs for endpoints. Where possible, use or expand the Generic endpoint setup as defined in SpriteGame.Application/Features/Generic/
- Use CQRS for commands and queries.
- Prefer modern C# features and syntax, like records, pattern matching, nullable reference types, primary constructors.
- Use XUnit for unit tests.
- Always use the existing generic IEntityRepository<T> for database access. Expand it if needed, but avoid creating new repositories for each entity.
- When adding endpoints, also add them to the /spritegame-request-collection workspace with example values.
- Use modern Svelte5 features only. Do not mix in older Svelte versions.