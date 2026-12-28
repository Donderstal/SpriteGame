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
- Shared Codebase: Contains shared logic, domain models and database access code.
  - SpriteGame.Application
  - SpriteGame.Domain
  - SpriteGame.Persistence

## Containerization
Each application is containerized using Docker. The Dockerfiles are located in the root of each application folder.

## Apphost
Ignore the SpriteGame.AppHost and SpriteGame.ServiceDefaults projects. They for local orchestration.