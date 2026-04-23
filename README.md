# FYP1 Management System

A web-based system for managing Final Year Project 1 (FYP1) supervisor selection, proposal submission, and evaluation process. Developed for SECP3106 Application Development course at Universiti Teknologi Malaysia (UTM).

## Team Member

| Team Member | Role |
|-------------|------|
| Camily Tang Jia Lei | Developer |

## System Overview

The FYP1 System facilitates the supervisor selection and proposal submission process for Final Year Project 1. The system supports three user roles:

| Role | Responsibilities |
|------|------------------|
| Admin | Manage academic programs, users, committee members |
| Student | Select supervisor, submit proposal, track status |
| Lecturer | Serve as supervisor, evaluator, or committee member |

## Key Features

### For Students
- Register and manage profile
- Upload examination slips
- Select supervisor from available lecturers
- Upload signed agreement form
- Submit proposal (online form or file upload)
- Track proposal status (supervisor approval, evaluator feedback)

### For Lecturers
- Serve as supervisor to review and approve proposals
- Serve as evaluator to evaluate assigned proposals
- Serve as committee member to approve supervisor selections and assign evaluators

### For Admin
- Manage academic programs
- Approve/reject user registrations
- Activate/deactivate users
- Manage committee members

## Technologies Used

| Category | Tools |
|----------|-------|
| Framework | ASP.NET Core MVC |
| Programming Language | C# |
| Database | SQL Server |
| Frontend | HTML, JavaScript |
| IDE | Visual Studio |

## Database Schema

The system uses 10 main entities:
- Student, ExamSlip, Staff, AcadProgram, Domain
- SelectingSupervisor, Agreement, Proposal
- AssigningEvaluator, EvaluatingProposal

## Localhost Installation

### Prerequisites
- SQL Server Express Edition
- SQL Server Management Studio (SSMS)
- Visual Studio

### Steps

1. Download and install SQL Server Express Edition
2. Download and install SQL Server Management Studio
3. Open SSMS and connect to your local SQL Server instance
4. Download and extract the project zip file
5. In SSMS, open and execute `fyp1_db.sql` to create the database
6. Open `fyp1.sln` in Visual Studio
7. Update the connection string in `appsettings.json` to match your SQL Server credentials
8. Build the solution (Build > Build Solution)
9. Start debugging (Debug > Start Debugging or press F5)

## User Credentials for Testing

| Role | Email | Password |
|------|-------|----------|
| Admin | admin@utm.my | 123456789 |
| Student | peter@graduate.utm.my | 123456789 |
| Lecturer | yihua@utm.my | 123456789 |
| Lecturer (Committee) | adam@utm.my | 123456789 |
