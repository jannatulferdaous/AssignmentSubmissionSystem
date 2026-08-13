# Assignment & Submission Management System

A role-based school/college assignment and submission system with Admin, Teacher, and Student roles — built for the OnnoRokom Projukti Limited Assistant Software Engineer recruitment project.

## Overview

Teachers create assignments for a specific class/subject, publish them (or keep them as drafts), and grade student submissions. Students see assignments for the classes they're enrolled in, submit a text answer and/or a file, and can update their submission until the deadline. Admins manage accounts, classes, subjects, subject-teacher assignments, and class-student enrollments. Every role restriction is enforced server-side — not just hidden in the UI.

## Tech Stack
- **Backend:** ASP.NET Core Web API (.NET 8), C#, EF Core 8, Clean Architecture (Domain / Application / Infrastructure / Api)
- **Database:** PostgreSQL (via `Npgsql.EntityFrameworkCore.PostgreSQL`)
- **Auth:** JWT bearer authentication, role-based authorization
- **Frontend:** Next.js 14 (App Router), React 18, TypeScript, Tailwind CSS
- **Testing:** xUnit, Moq, EF Core InMemory provider

## Project Structure
```
backend/
  src/
    AssignmentSubmissionSystem.Domain/          entities + enums, no dependencies
    AssignmentSubmissionSystem.Application/      DTOs, service interfaces
    AssignmentSubmissionSystem.Infrastructure/   EF Core DbContext, entity configs, JWT/password/file services, seed data
    AssignmentSubmissionSystem.Api/              controllers, Program.cs, JWT/Swagger/CORS wiring
  tests/
    AssignmentSubmissionSystem.Tests/            xUnit tests (authorization, business rules, submission workflow)
frontend/
  src/
    app/
      login/                    login page
      admin/                    Users, Classes, Subjects, Enrollments, Teacher Assignments
      teacher/                  assignment list/create/edit/publish, submissions + grading
      student/                  assignment list, detail + submit (text/file), grades
    components/                 shared UI (DashboardHeader)
    context/                    AuthContext (login/logout/session)
    hooks/                      useFetch (typed loading/success/error state)
    lib/                        typed API client + per-resource API functions
    types/                      TypeScript types mirroring every backend DTO
    middleware.ts                role-based route protection
```

## Data Model

- **User** — single table for Admin/Teacher/Student, distinguished by `Role`.
- **Class** — a class/course (e.g. "Class 10").
- **Subject** — belongs to exactly one Class.
- **Enrollment** — many-to-many join between Student and Class.
- **TeacherAssignment** — join between Teacher and Subject.
- **Assignment** — belongs to a Subject, created by a Teacher, has `Draft`/`Published` status.
- **Submission** — one per (Assignment, Student) pair; text answer and/or uploaded file; carries status, marks, feedback.

### Assumptions (per the brief's instruction to document them)
- Student ↔ Class is many-to-many — a student can be enrolled in multiple classes/courses.
- Only an Admin can create user accounts — there is no public self-registration flow, and no password-reset flow (Admin sets the initial password).
- A submission may include a text answer, an uploaded file, or both (not specified either way in the brief).
- A student sees only `Published` assignments in classes they're enrolled in; `Draft` assignments are visible only to the teacher who created them.
- Uploaded files are stored on local disk under `Storage:UploadsPath`, not cloud storage — reasonable for this project's scope; an `IFileStorageService` abstraction is in place so a cloud provider could be swapped in without touching any controller.

## API Endpoints

All routes except `POST /api/auth/login` require a `Bearer` JWT.

| Method & Route | Role | Purpose |
|---|---|---|
| `POST /api/auth/login` | none | Returns a JWT + user info |
| `GET/POST /api/users` | Admin | List / create accounts |
| `GET/POST /api/classes` | any / Admin | List classes / create a class |
| `GET/POST /api/subjects` | any / Admin | List subjects / create a subject |
| `GET/POST/DELETE /api/enrollments` | Admin | Manage student↔class enrollment |
| `GET/POST /api/teacher-assignments` | Admin, Teacher (own only) | Assign a teacher to a subject / list assignments |
| `GET /api/assignments` | any | Role-scoped list (Admin: all · Teacher: own · Student: published + enrolled) |
| `GET /api/assignments/{id}` | any | Single assignment (same visibility rule) |
| `POST /api/assignments` | Teacher | Create — must be assigned to the subject |
| `PUT /api/assignments/{id}` | Teacher | Update — owner only |
| `PATCH /api/assignments/{id}/status` | Teacher | Publish/unpublish — owner only |
| `DELETE /api/assignments/{id}` | Teacher | Delete — owner only |
| `POST /api/assignments/{id}/submissions` | Student | Submit/update (text and/or file) — enrolled + before deadline |
| `GET /api/assignments/{id}/submissions` | Teacher/Admin | List submissions for grading |
| `GET /api/assignments/{id}/submissions/mine` | Student | View own submission |
| `GET /api/submissions/{id}/file` | owner/teacher/Admin | Download the submitted file |
| `PUT /api/submissions/{id}/grade` | Teacher | Marks (0–MaxMarks), feedback, status — owner only |

## Demo Credentials (seeded automatically on first run)

| Role | Email | Password |
|---|---|---|
| Admin | admin@demo.com | Admin@123 |
| Teacher | teacher@demo.com | Teacher@123 |
| Student | student@demo.com | Student@123 |

Seed data also includes 2 classes, 2 subjects, a teacher assignment, a student enrollment, and one published + one draft assignment — the app is populated the moment the backend starts, no manual setup needed.

## Setup Instructions

### Prerequisites
- .NET 8 SDK
- Node.js 18+ and npm
- PostgreSQL 14+ running locally (or via Docker)

### 1. Backend — configure your local environment
```bash
cd backend/src/AssignmentSubmissionSystem.Api
cp appsettings.Development.json.example appsettings.Development.json
```
Edit `appsettings.Development.json` and set `ConnectionStrings:DefaultConnection` and `Jwt:Key`. This file is git-ignored — never commit real credentials. See the root `.env.example` for the full list of variables the project uses.

### 2. Backend — restore and build
```bash
cd backend
dotnet new sln -n AssignmentSubmissionSystem
dotnet sln add src/**/*.csproj tests/**/*.csproj
dotnet restore
```

### 3. Backend — create and apply the initial migration
```bash
cd src/AssignmentSubmissionSystem.Api
dotnet ef migrations add InitialCreate --project ../AssignmentSubmissionSystem.Infrastructure --startup-project .
dotnet ef database update --project ../AssignmentSubmissionSystem.Infrastructure --startup-project .
```
(`dotnet run` also applies pending migrations automatically on startup — generating the migration file itself is a one-time step.)

### 4. Backend — run the API
```bash
dotnet run --project .
```
This also seeds the demo accounts on first run. Swagger UI is at `https://localhost:<port>/swagger` in development — use "Authorize" with `Bearer <token>` from a login response to call protected endpoints. Note the port shown in the console output.

### 5. Frontend — configure and run
```bash
cd frontend
cp .env.local.example .env.local
```
Edit `.env.local` so `NEXT_PUBLIC_API_BASE_URL` points at your running backend (e.g. `http://localhost:5000/api` — match the port from step 4).
```bash
npm install
npm run dev
```
Open `http://localhost:3000` — you'll be redirected to `/login`.

## Business Rules Implemented
- A teacher can only create an assignment for a subject they're actually assigned to teach (checked server-side, not just hidden in the UI).
- Only the owning teacher can update, publish/unpublish, or delete their assignment, or grade its submissions.
- A student can only see/submit to `Published` assignments in classes they're enrolled in — `Draft` assignments are invisible to students entirely.
- A student submission is one row per (assignment, student) — resubmitting updates the same row rather than creating a duplicate.
- Submissions (create or update) are rejected once the assignment's deadline has passed.
- Marks recorded by a teacher must be between 0 and the assignment's `MaxMarks` (validated both client-side, for instant feedback, and server-side, which is the actual enforcement).
- Uploaded files are restricted by extension (`.pdf .doc .docx .txt .jpg .jpeg .png`) and a 10MB size limit.
- A Teacher querying `/api/teacher-assignments` is always scoped to their own assignments server-side, regardless of any `teacherId` they pass — a client can't widen its own access by editing a query parameter.

## Running the Tests
```bash
cd backend
dotnet test
```
Uses EF Core's InMemory provider (a fresh isolated database per test — no PostgreSQL connection needed) and Moq for `IPasswordHasher`, `IJwtTokenGenerator`, and `IFileStorageService`.

### What's covered
| Area | Tests |
|---|---|
| **Authorization** | Teacher can't create an assignment for a subject they're not assigned to · non-owning teacher can't update/grade another teacher's assignment/submission · a Teacher's own-assignment query can't be widened via a spoofed `teacherId` |
| **Assignment visibility** | Student sees only Published assignments in classes they're enrolled in · unenrolled student sees nothing · teacher sees only their own assignments |
| **Submission workflow** | First submission creates a row, a second submission updates the same row (upsert, not a duplicate) · rejected once the deadline has passed · rejected if enrolled in a different class · rejected when neither text nor file is provided |
| **Grading rules** | Marks rejected when they exceed the assignment's `MaxMarks` · valid marks/feedback/status recorded correctly |
| **Data-integrity rules** | Enrolling the same student in the same class twice is rejected · assigning the same teacher to the same subject twice is rejected |
| **Auth** | Login succeeds and returns a token for valid credentials · rejected (same generic error) for a wrong password or an unknown email |

## Known Limitations
- Backend tests are controller-level tests against an in-memory database, not full HTTP integration tests via `WebApplicationFactory` — a reasonable scope tradeoff; a natural next addition.
- No frontend automated tests in this submission (backend testing was the brief's explicit requirement); the frontend was built with the same business rules mirrored client-side for UX.
- No password-reset/change-password flow — out of scope per the brief, Admin sets initial passwords.
- Uploaded files are stored on local disk, not cloud storage (see Assumptions).
- No pagination or advanced filtering — explicitly listed as optional in the brief.
- No Docker configuration included — explicitly listed as optional in the brief.
