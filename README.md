# Assignment 2 - Software Engineering

This repository contains the solutions for Assignment 2 of the Software Engineering (CNPM) course. It consists of two main projects showcasing different architectural approaches: a traditional Windows Forms application and a modern ASP.NET Core MVC application.

## Links

- **Video Demo:** [Link](https://www.youtube.com/watch?v=-oq-3hPpdEg&t=6s)

## Project Overview

### 1. Assignment2_Exer1 (WinForms, 3-Tier Architecture)

A desktop application built using **.NET Framework 4.7.2** and **Entity Framework 6**.

- **Architecture:** 3-Tier (UI: `WinFormUI`, Business Logic: `BLL`, Data Access: `DAL`)
- **Features:** Login, Items/Agents/Orders Management.
- **Database:** Auto-generated using Code-First and seeded automatically upon first run (`LocalDB`).
- **Unit Tests:** Includes MSTest project (`Assignment2_Exer1.Tests`) testing `UserService` and `ItemService`.

### 2. Assignment2_Exer4 (ASP.NET Core MVC)

A web application built using **.NET 10.0** and **Entity Framework Core**.

- **Architecture:** MVC (Model-View-Controller)
- **Features:** Responsive web interface for managing Items, Agents, Orders, Users, and Reports.
- **Database:** Auto-generated and seeded upon first run using EF Core Code-First (`LocalDB`).
- **Unit Tests:** Includes xUnit project (`Assignment2_Exer4.Tests`) using InMemory Database to test Controllers.

---

## How to Run the Source Code

### Prerequisites

- [Visual Studio 2022](https://visualstudio.microsoft.com/) (Recommended) with the following workloads:
  - .NET desktop development (for WinForms)
  - ASP.NET and web development (for MVC)
- [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download) (For Exer4)
- SQL Server LocalDB (Usually installed alongside Visual Studio)

### Option 1: Running via Visual Studio (Recommended)

1. Open the solution file if you have one, or open the individual project folders in Visual Studio.
2. **For Exer1:**
   - Right-click the `WinFormUI` project in Solution Explorer and select **Set as Startup Project**.
   - Press **F5** or click **Start** to run the application.
3. **For Exer4:**
   - Right-click the `Assignment2_Exer4` project in Solution Explorer and select **Set as Startup Project**.
   - Press **F5** or click **Start** (via IIS Express or Kestrel) to run the web app in your browser.

### Option 2: Running via Command Line (Terminal)

Open a terminal (PowerShell or Command Prompt) and navigate to the project directory.

**To run Exer4 (ASP.NET Core MVC):**

```bash
cd Assignment2_Exer4/Assignment2_Exer4
dotnet run
```

_After running, open your browser and go to the URL provided in the console (usually `http://localhost:5000` or `https://localhost:5001`)._

**To run Exer1 (WinForms):**
Because this is a .NET Framework desktop application, the easiest way is to build it and run the executable.

```bash
cd Assignment2_Exer1
dotnet build
# To run the app (Windows only):
.\WinFormUI\bin\Debug\WinFormUI.exe
```

---

## How to Run Unit Tests

We have implemented Unit Tests for both projects to ensure data integrity and business logic accuracy.

**To test Exer4:**

```bash
cd Assignment2_Exer4/Assignment2_Exer4.Tests
dotnet test
```

**To test Exer1:**

```bash
cd Assignment2_Exer1/Assignment2_Exer1.Tests
dotnet test
```

## Default Accounts

When the database is generated for the first time, it will automatically populate some sample data. You can log in using the following credentials:

- **Username:** `admin`
- **Password:** `admin123`
