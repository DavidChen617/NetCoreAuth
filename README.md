# NetCoreAuth

A practice project for implementing an authentication system in ASP.NET Core, built with clean architecture principles.

## Features

- User registration and login with email/password
- JWT access token + refresh token (with rotation)
- Role-based authorization

## Tech Stack

- ASP.NET Core (.NET 10)
- Entity Framework Core (SQLite)
- [CoreMesh](https://github.com/chendavid/CoreMesh) — dispatching, validation, result handling

## Project Structure

```
src/NetCoreAuth/
├── Api/            # Endpoints
├── Application/    # Use cases, interfaces
├── Domain/         # Aggregates, value objects
└── Infrastructure/ # EF Core, repositories, auth services
```

## Auth Flow

### Register
`POST /api/auth/register` — creates a user with hashed password via `UserAuthProvider`

### Login
`POST /api/auth/login` — returns JWT access token (15 min) + refresh token (7 days)

### Refresh
`POST /api/auth/refresh` — rotates refresh token and issues new access token

### Logout
`POST /api/auth/logout` — revokes refresh token

## Domain Model

```
User
├── UserAuthProvider  (local / google / line)
└── RefreshToken
```
