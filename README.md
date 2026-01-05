# Online Course Platform

A modern full-stack application built with .NET 8 (Clean Architecture) and React (Vite).

## Prerequisites

- .NET 8 SDK
- Node.js 18+
- PostgreSQL
- Docker (Optional)

## Quick Start (Docker)

The easiest way to run the entire environment is using Docker Compose:

```bash
docker compose up --build
```

This will start:
- Backend API: http://localhost:5165 (Swagger: http://localhost:5165/swagger)
- Frontend: http://localhost:3000
- PostgreSQL Database (connected to Remote or Local depending on config)

## Manual Setup

### Database
Ensure you have a PostgreSQL server running. Update the connection string in `backend/src/CoursePlatform.API/appsettings.json` if necessary.

### Backend

1. Navigate to the backend folder:
   ```bash
   cd backend
   ```
2. Run migrations and seed data (test user is created automatically):
   ```bash
   dotnet run --project src/CoursePlatform.API/CoursePlatform.API.csproj
   ```
   
   The API will be available at `http://localhost:5165`.

### Frontend

1. Navigate to the frontend folder:
   ```bash
   cd frontend
   ```
2. Install dependencies:
   ```bash
   npm install
   ```
3. Start the development server:
   ```bash
   npm run dev
   ```
   
   The application will open at `http://localhost:5173` (or port 3000 if running via Docker).

## Test User

- **Email**: test@example.com
- **Password**: Password123!

## Architecture

The solution follows **Clean Architecture** principles:

- **Domain**: Entities and pure business logic. No external dependencies.
- **Application**: Service interfaces and DTOs. Defines use cases.
- **Infrastructure**: Implementation of data access (EF Core), external services (JWT), and repositories.
- **API**: REST Controllers and entry point configuration.

## Tests

To run unit tests:

```bash
cd backend
dotnet test
```

## Implemented Features

- **Backend**:
  - Full RESTful API
  - JWT Authentication + Identity
  - Business Validations (Publishing rules, Unique ordering)
  - Soft Delete
  - Pagination and Filtering
  
- **Frontend**:
  - React + Vite + Modern Vanilla CSS (Glassmorphism)
  - State Management with React Context
  - Complete CRUD for Courses and Lessons
  - Lesson Reordering
  - Responsive Design

## Author

Developed as a technical assessment.
