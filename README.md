# Learning Management System (LMS)

A Learning Management System built with **ASP.NET Core MVC** using C# and .NET.

This project is developed as a learning project to explore the .NET ecosystem while implementing software development best practices and scalable application architecture.

## Tech Stack

- **Framework:** ASP.NET Core MVC
- **Language:** C#
- **Runtime:** .NET
- **Frontend:** Razor Views, HTML, CSS, JavaScript
- **Version Control:** Git & GitHub

## Project Initialization

Follow these steps to create the project from scratch.

### 1. Create the Root Directory

```bash
mkdir LearningManagementSystem
cd LearningManagementSystem
```

### 2. Create the Solution

```bash
dotnet new sln -n LearningManagementSystem
```

The solution acts as a container for organizing multiple projects within the application.

### 3. Create the ASP.NET Core MVC Project

```bash
dotnet new mvc -n LMS.Web
```

This command generates an ASP.NET Core MVC web application with the default MVC structure.

### 4. Add the Project to the Solution

```bash
dotnet sln add LMS.Web/LMS.Web.csproj
```

This registers the web project inside the solution.

### 5. Run the Application

```bash
cd LMS.Web
dotnet watch run
```

The application will start locally. Open the URL displayed in the terminal to access the website.

## Project Structure

```text
LearningManagementSystem/
├── LearningManagementSystem.slnx
└── LMS.Web/
    ├── Controllers/
    ├── Models/
    ├── Views/
    ├── wwwroot/
    ├── Properties/
    ├── Program.cs
    ├── appsettings.json
    └── LMS.Web.csproj
```

## Getting Started

### Prerequisites

Make sure you have installed:

- [.NET SDK](https://dotnet.microsoft.com/download)
- [Visual Studio Code](https://code.visualstudio.com/)
- [C# Dev Kit](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csdevkit)
- [Git](https://git-scm.com/)

### Installation

1. Clone the repository:
   ```bash
   git clone https://github.com/USERNAME/LearningManagementSystem.git
   ```
2. Navigate to the project directory:
   ```bash
   cd LearningManagementSystem/LMS.Web
   ```
3. Run the application:
   ```bash
   dotnet watch run
   ```
4. Open the local URL displayed in your terminal.

## Development Roadmap

- [x] Initialize ASP.NET Core MVC project
- [x] Configure Solution and Project structure
- [ ] Implement Course Management (CRUD)
- [ ] Integrate Entity Framework Core
- [ ] Configure Database Connection
- [ ] Implement Authentication and Authorization
- [ ] Implement Role and Permission Management
- [ ] Develop Student Management
- [ ] Develop Instructor Management
- [ ] Develop Learning Materials Management
- [ ] Implement Clean Architecture

## Project Goals

- Learn ASP.NET Core MVC and C#.
- Understand the .NET application architecture.
- Implement RESTful APIs and web application development.
- Apply clean code and software engineering principles.
- Build a scalable Learning Management System.

## License

This project is developed for educational and portfolio purposes.
