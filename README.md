# VanguardATS — Applicant Tracking System

A clean-architecture **ASP.NET Core 9.0 Web API** with an integrated JavaScript frontend for managing job postings, applicant profiles, and recruitment workflows using JWT role-based authentication.

## Tech Stack
- **Backend:** ASP.NET Core 9.0 Web API, C#
- **Frontend:** HTML5, CSS3, Vanilla JavaScript (`wwwroot/index.html`)
- **Architecture:** Clean Architecture (`Domain`, `Application`, `Infrastructure`, `API`)
- **Database:** SQL Server & Entity Framework Core
- **Security:** JWT Bearer Authentication, Role-Based Authorization (`Employer`, `Applicant`), BCrypt Password Hashing
- **Serialization:** `JsonStringEnumConverter` for human-readable enum payloads

## Key Features
- **Authentication & Authorization:**
  - User registration and login with JWT token generation and role claims (`Applicant`, `Employer`).
  - Protected endpoints based on user roles.
- **Jobs Management:**
  - Employers can publish new job openings (`FullTime`, `PartTime`, `Contract`, `Internship` / `Onsite`, `Remote`, `Hybrid`).
  - Public job listing with live search and filtering by title or location.
- **Applications & Pipeline Workflow:**
  - Applicants can apply for jobs with a cover letter and track their submitted applications.
  - Employers can view applicants for each job and update candidate stages across the exact backend enum pipeline:
    - `Applied` → `Screening` → `TechnicalRound` → `Interview` → `Offer` / `Rejected`
  - **Live Dashboard Views:** Dedicated tabs for Job Openings, Applicants, Scheduled Interviews, Talent Pipeline, Analytics, and Settings.

## API Endpoints

### Auth
- `POST /api/auth/register` — Register as Applicant or Employer
- `POST /api/auth/login` — Login and receive JWT token

### Jobs
- `GET /api/jobs` — Get all published jobs
- `POST /api/jobs` — Create a new job *(Employer only)*

### Applications
- `POST /api/applications` — Apply for a job *(Applicant only)*
- `GET /api/applications/my` — View current applicant's applications *(Applicant only)*
- `GET /api/applications/job/{jobId}` — View applications for a specific job *(Employer only)*
- `PATCH /api/applications/{id}/stage` — Update application stage *(Employer only)*

## Project Structure
```text
VanguardATS/
├── VanguardATS.Domain/         # Entities & Enums (UserRole, JobType, WorkMode, ApplicationStage)
├── VanguardATS.Application/    # DTOs, Interfaces & Business Logic
├── VanguardATS.Infrastructure/ # EF Core DbContext, Migrations & Repositories
└── VanguardATS.API/            # Controllers, Program.cs & wwwroot/index.html
