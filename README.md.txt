# CampusGrade – Student Marks Manager

A desktop-based student academic management application built using C# and Windows Forms. CampusGrade helps students organise their subjects, record marks, monitor academic performance and track their progress through a personalised dashboard.

## Overview

CampusGrade provides a simple and organised way to manage academic results. Students can create an account, sign in and access a dashboard displaying their academic performance.

The application automatically calculates averages, assigns grades and identifies passed subjects and distinctions.

## Features

- **Student Authentication:** Student registration and login with password hashing.
- **Personalised Dashboard:** Welcome screen displaying the student's name.
- **Subject Management:** Add, edit and delete academic subjects.
- **Automatic Grade Calculation:** Grades and pass/fail statuses are calculated automatically.
- **Performance Statistics:** Displays total subjects, overall average, passed subjects and distinctions.
- **Data Persistence:** Stores student account information and subject records locally using JSON.
- **Interactive Results Table:** Displays subject names, marks, grades and statuses.
- **Logout Functionality:** Allows students to securely exit their dashboard.

## Grade Classification

| Mark Range | Grade | Status |
|---|---|---|
| 75–100% | Distinction | Passed |
| 70–74% | Merit | Passed |
| 50–69% | Pass | Passed |
| Below 50% | Fail | Failed |

*These are the application's configured grade boundaries.*

## Technologies Used

- C#
- .NET Windows Forms
- Visual Studio
- JSON
- System.Text.Json
- PBKDF2 password hashing

## Project Structure

```text
CampusGrade/
│
├── Models/
│   ├── Subject.cs
│   └── StudentAccount.cs
│
├── Services/
│   ├── GradeService.cs
│   ├── StorageService.cs
│   └── AuthenticationService.cs
│
├── MainForm.cs
├── LoginForm.cs
├── Program.cs
└── CampusGrade.sln
```

## Getting Started

### Requirements

- Windows operating system
- Visual Studio
- .NET 6 or later with Windows Forms support

### Installation

1. Clone the repository:

```bash
git clone https://github.com/buildwithntiyiso/CampusGrade.git
```

2. Open the `CampusGrade.sln` solution in Visual Studio.

3. Restore the required dependencies if prompted.

4. Build the solution.

5. Run the application.

6. Create a student account and start managing your academic results.

## Data Storage

CampusGrade stores its data locally on the computer in the following directory:

```text
%LocalAppData%\CampusGrade
```

The application uses JSON files to save student account information and subject records.

## Future Improvements

- Subject performance charts and visual analytics.
- Export academic reports to PDF.
- Semester-based subject organisation.
- Database integration using SQL Server.
- Multiple student account support.

## Developer

**Ntiyiso Mlambo**

GitHub: [@buildwithntiyiso](https://github.com/buildwithntiyiso)

LinkedIn: [Ntiyiso Mlambo](https://www.linkedin.com/in/ntiyiso-mlambo-76a302454/)

---

*CampusGrade is a personal software development project built to demonstrate C# programming, object-oriented programming, Windows Forms development and data management.*
