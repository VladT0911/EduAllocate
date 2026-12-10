# EduAllocate

### High School Admission & Student Allocation Platform

\<p align="center">   A digital platform designed to simplify and modernize the Romanian high school admission process. \</p>

---

## About The Project

EduAllocate is a web-based platform designed to digitalize the high school admission process following the Romanian National Evaluation Exam (*Evaluarea Națională*).

The application provides a centralized environment where student examination results, admission preferences, and high school allocation can be managed digitally.

Instead of requiring parents and students to visit educational institutions physically to submit their high school preferences, EduAllocate allows parents to manage the entire preference submission process online.

The system uses students' admission averages, submitted preferences, available seats, and applicable tie-breaking criteria to automate the allocation process and assist educational institutions in organizing students into classes.

## Main Features

### Student Management

- Centralized student database.
- Management of Romanian Language and Mathematics examination grades.
- Automatic calculation of admission averages.
- Access to student admission information.

### Authentication & Authorization

- Secure authentication system.
- Role-based access control.
- Parent and administrative accounts.
- Parent-to-student account association.

### High School & Specialization Management

- Management of high schools and their educational profiles.
- Configuration of available specializations.
- Management of admission capacity and available seats.
- Configuration of classes for each academic year.

### Admission Preferences

- Parents can select high schools and specializations.
- Preferences are submitted in a specific priority order.
- Digital submission and management of admission preferences.
- Preference validation and submission deadlines.

### Automated Student Allocation

- Allocation based on admission averages.
- Consideration of submitted preferences and their priority.
- Application of tie-breaking criteria.
- Allocation according to available seats.
- Generation of student allocation results.

### Class Management

- Automatic generation of student lists for each specialization.
- Organization of allocated students into classes.
- Class capacity validation.
- Administrative review and approval of class compositions.

### Results & Notifications

- Online access to admission results.
- Parent notifications regarding allocation results.
- Publication of final student lists.

## How It Works

The application follows a structured admission workflow:

1. **Student Registration** – Student information and examination grades are registered in the system.
2. **Average Calculation** – The system calculates the admission average according to the applicable admission methodology.
3. **High School Configuration** – Educational institutions, specializations, and available seats are configured.
4. **Preference Submission** – Parents select and submit high school preferences in priority order.
5. **Student Allocation** – The allocation engine processes students based on their averages, preferences, available seats, and applicable tie-breaking rules.
6. **Class Formation** – Students are organized into classes based on their allocated specializations and available capacity.
7. **Results Publication** – Final allocation results are published and made available to parents.

## Technology Stack

| Component         | Technology                |
| ----------------- | ------------------------- |
| Backend           | C# / ASP.NET Core Web API |
| Frontend          | JavaScript / React        |
| Database          | TBD                       |
| ORM               | Entity Framework Core     |
| Authentication    | ASP.NET Core Identity     |
| API Documentation | Swagger / OpenAPI         |
| Deployment        | TBD                       |

*The technology stack will be updated as development progresses.*

## Architecture

The application is designed around Domain-Driven Design (DDD) principles, using logically separated bounded contexts.

The main contexts include:

- **Student Management** – Student records and examination results.
- **Admission Configuration** – High schools, specializations, and available seats.
- **Parent Portal** – Parent accounts and admission preferences.
- **Admission Allocation** – Student allocation and admission rules.
- **Class Management** – Class formation and administrative approval.
- **Notification & Results** – Result publication and parent notifications.

The initial implementation is intended to follow a Modular Monolith architecture, allowing the different business modules to remain logically independent while sharing the same application infrastructure.

## Project Structure

```text
EduAllocate/
├── src/
│   ├── EduAllocate.API/
│   ├── Modules/
│   │   ├── StudentManagement/
│   │   ├── AdmissionConfiguration/
│   │   ├── ParentPortal/
│   │   ├── AdmissionAllocation/
│   │   ├── ClassManagement/
│   │   └── Notifications/
│   └── Shared/
│
├── tests/
│   ├── UnitTests/
│   └── IntegrationTests/
│
└── README.md
```

## Screenshots

Screenshots of the application will be added as development progresses.

## Getting Started

Installation and setup instructions will be provided once the initial development environment and database configuration are finalized.

## Deployment

The application is intended to be deployed as a publicly accessible web platform.

Deployment information and the live application URL will be added once available.

## Future Improvements

- Advanced admission allocation algorithm.
- Configurable admission and tie-breaking rules.
- Administrative dashboard with allocation statistics.
- Email and in-app notifications.
- Detailed allocation reports.
- Improved accessibility and responsive design.

## Project Status

**In Development**

EduAllocate is currently in the planning and design phase. Features and technical implementation details will be updated as the project evolves.

---

*EduAllocate – Making high school admission simpler, more accessible, and more transparent.*
