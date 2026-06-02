# Student Resource Portal

An accessible, modern, dynamic, and data-driven ASP.NET Core MVC web application designed to help university students—especially international students or those requiring extra academic and mental health support—access learning resources, organize workloads, and submit welfare assistance tickets.

Developed for **ITEC323 Web and Mobile Application Development**, **Assessment 3 – Mobile Website Development Project**.

---

## 1. Project Overview & Assessment Purpose

This project demonstrates the design and implementation of a professional, mobile-first dynamic website built on ASP.NET Core. The application addresses the academic, structural, and wellbeing struggles that university students face. By using a fully responsive framework, it ensures that students who do not have access to a desktop computer can accomplish all tasks and seek official assistance directly from their smartphones over mobile bandwidth.

---

## 2. Key Assessment Rubric Alignments

*   **Professional Dynamic Website**: Fully functional data-driven pages for browsing, details, custom study planner, bookmarked bookmarks, support form inbox, and admin dashboards.
*   **HTML, CSS & ASP.NET Core MVC**: Uses HTML5 semantic tags, custom site-wide animations, and a structured C# architecture (Models, Views, Controllers, ViewModels, and Data layers).
*   **User Input Validation**: Strong server-side annotations and client-side scripts preventing invalid emails, student IDs, null inputs, or excessive string lengths.
*   **Server-Side Security**: Configured with ASP.NET Core Identity. Integrates dynamic navigation and route authorization checks separating anonymous guests, standard student accounts, and system administrators.
*   **Error Handling**: Protected database operations inside try/catch blocks with customized feedback models, safe concurrency collision catching, and user-friendly error landing areas.
*   **Responsive & Mobile-First Design**: Engineered with a Tailwind CSS grid/flex layout system, custom CSS drawer scripts, and scaling elements optimized for viewport widths from 375px up to 1440px.

---

## 3. Technology Stack

*   **Backend Framework**: ASP.NET Core 10.0 MVC (Model-View-Controller)
*   **Language**: C# 13
*   **Database Engine**: SQLite (Zero-configuration database file, cross-platform out-of-the-box!)
*   **ORM (Database Access)**: Entity Framework Core 10.0
*   **Security & Identity**: ASP.NET Core Identity
*   **Frontend Design CSS**: Tailwind CSS CDN configuration & Custom styles in `site.css`
*   **Scripting**: Vanilla JavaScript for responsive mobile navbar drawer actions

---

## 4. Database Schema & Relationships

The database is built on **six core models** with strict cascade paths and composite unique keys defined under `OnModelCreating`:

1.  **ApplicationUser** (extends `IdentityUser`): Represents student or admin profiles, containing custom university properties `FullName` and `StudentId`.
    *   *One-to-Many*: Has many `SavedResources`
    *   *One-to-Many*: Has many `StudyTasks`
2.  **ResourceCategory**: Subject areas (e.g. Programming, Database, Wellbeing).
    *   *One-to-Many*: Has many `StudentResources`
3.  **StudentResource**: Details of learning files, images, links, authors, and accessibility notes.
    *   *Many-to-One*: Belongs to a `ResourceCategory`
    *   *One-to-Many*: Has many `SavedResources`
4.  **SavedResource**: Junction bookmark table linking `ApplicationUser` and `StudentResource`.
    *   *Composite Index*: Enforces unique combinations of `UserId` + `ResourceId` to prevent duplicate bookmarks.
5.  **StudyTask**: Simple workload elements containing a title, due date, notes, complete toggles, and color-coded priority markers.
    *   *Many-to-One*: Belongs to a specific `ApplicationUser`.
6.  **SupportRequest**: Emergent support ticket submitted by guest or authenticated student. Pre-fills authenticated student fields.

---

## 5. How to Run the Project Locally

No database server configuration is required. The system compiles a self-contained SQLite file (`StudentResourcePortal.db`) inside the project root on the first launch.

### Prerequisites
*   [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
*   [Visual Studio 2022](https://visualstudio.microsoft.com/vs/) (or VS Code / Rider)

### Option A: Running from Terminal (Recommended)
1.  Open your shell (PowerShell or Command Prompt) and navigate to the project directory:
    ```bash
    cd "C:\UNI Folders\323_Final_Assigment"
    ```
2.  Restore dependencies and compile the assembly:
    ```bash
    dotnet build
    ```
3.  Launch the local kestrel server:
    ```bash
    dotnet run
    ```
4.  Open your web browser and navigate to the local address output in your terminal (usually `https://localhost:7143` or `http://localhost:5018`).

### Option B: Running from Visual Studio 2022
1.  Launch Visual Studio 2022 and choose **Open a project or solution**.
2.  Select `StudentResourcePortal.csproj` or the directory.
3.  Set the run configuration target to **StudentResourcePortal** (Kestrel icon) or **IIS Express**.
4.  Press **F5** or click the green Play button to compile, execute database updates automatically, and launch your browser.

---

## 6. How to Re-generate Migrations (If Models Change)

If you modify attributes or add new models inside the `Models/` folder, run these commands to update your database:

1.  Add a new migration:
    ```bash
    dotnet ef migrations add <MigrationName>
    ```
2.  Apply changes to the local SQLite database file:
    ```bash
    dotnet ef database update
    ```

---

## 7. Default System Accounts (Seeded)

For testing all system functions, utilize these seeded accounts:

### 1. System Administrator
*   **Role**: Admin (Full CRUD for resources, dashboard metrics, support queue inspector)
*   **Email**: `admin@studentportal.com`
*   **Password**: `Admin@12345`

### 2. General Student Account
Register a new student account using the **Register** button in the header.
*   **Role**: Student (Browse materials, bookmark items, interactive study tasks, support tickets)
*   **Parameters**: Validates standard parameters like Full Name, Student ID, and passwords.

---

## 8. Suggested Screenshots for Your Report

To achieve high marks in your written report, capture and annotate these visual interface features:
1.  **Home Page Desktop & Mobile Views**: Demonstrates modern layout, responsive grid scaling, and clean Tailwind university aesthetics.
2.  **Registration Validation**: Capture the warning icons/red feedback summaries when registering with weak passwords or blank student IDs.
3.  **Filtered Resource Grid**: Demonstrate search filtering (e.g. typing "C#" or filtering by "Student Wellbeing" category) showing responsive category badges and featured pills.
4.  **Accessibility Details Block**: Highlight the detailed accessibility notes section on a resource details page.
5.  **Saved Resources List**: Show a bookmarked resource listed inside the Student Saved panel after checking the save toggle.
6.  **Interactive Study Task Planner**: Capture task items highlighting the different border colors based on High (red), Medium (amber), and Low (green) priority levels. Also show checking off items dynamically.
7.  **Support Request Submission & Success View**: Show the Emergency request form with filled parameters and the resulting success redirect screen.
8.  **Admin Dashboard Graphs & Logs**: Capture the analytical counts cards, recent support inboxes list, and details of student wellbeing request logs.

---

## 9. Suggested 5-Minute Presentation Outline

Structure your video recording or live demonstration as follows:

*   **Slide 1: Concept & Vulnerability Focus (1 min)**: Introduce the Student Resource Portal. Explain the focus on international and vulnerable students (mobile accessibility, emergencies support, study materials).
*   **Live Demo Phase A: Responsive UX (1 min)**: Open the portal in desktop and toggle the browser's developer console device simulator to showcase mobile viewport scaling (hamburger nav, stacked card grids, touch-friendly buttons).
*   **Live Demo Phase B: Student Account Actions (1.5 mins)**:
    *   Register a new fictional student profile.
    *   Go to Browse Resources, filter by Wellbeing, and click "Save Resource".
    *   Navigate to Saved Resources to show the bookmark has been registered.
    *   Go to Study Planner, add an upcoming C# homework deadline, and check off a task.
    *   Submit a wellbeing ticket using the Emergency Support request form.
*   **Live Demo Phase C: Admin Operations (1 min)**: Log out and sign in using `admin@studentportal.com`. Open the Admin Dashboard to show metrics, view the newly submitted emergency wellbeing ticket, and show how category management works.
*   **Slide 2: Security & Error Handling Summary (0.5 mins)**: Briefly detail how ASP.NET Core Identity secures sessions, how SQLite ensures zero-config local runs, and how try/catch parameters prevent platform downtime.
