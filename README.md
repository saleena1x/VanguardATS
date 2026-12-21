# VanguardATS — Applicant Tracking System API

A clean-architecture **ASP.NET Core 9.0 Web API** for managing job postings, applicant profiles, and recruitment workflows with JWT role-based authentication.

## Tech Stack
- **Backend:** ASP.NET Core 9.0 Web API, C#
- **Architecture:** Clean Architecture (`Domain`, `Application`, `Infrastructure`, `API`)
- **Database:** SQL Server & Entity Framework Core
- **Security:** JWT Bearer Authentication, Role-Based Authorization (`Employer`, `Applicant`), BCrypt Password Hashing

## Key Features
- **Authentication:** User registration and login with JWT token generation and role claims.
- **Jobs Management:** Create and retrieve job postings with salary ranges, job types, work modes, and deadlines.
- **Applications Workflow:**
  - Applicants can apply for jobs and view their submitted applications.
  - Employers can view applications for their posted jobs and update application stages (`Applied`, `Shortlisted`, `Interview`, `Rejected`, etc.).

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
