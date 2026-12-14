# Inkwell Staff Manager

A C# console application that manages the staff of a fictional tattoo studio. Employees are stored in a SQLite database, so everything you add, change, or remove is still there the next time the program runs. The app calculates weekly pay for three kinds of employees and prints payroll reports, a staff directory, and paystubs.

## Demo Video

[Watch the 5 minute demo on YouTube](PASTE-YOUR-YOUTUBE-LINK-HERE)

## Features

- Add, view, update, and remove employees (full CRUD) stored in SQLite
- Three employee types, each with its own pay rule:
  - **Shop Manager** (salaried): annual salary divided by 52 weeks
  - **Apprentice** (hourly): time and a half after 40 hours
  - **Tattoo Artist** (commission): a percentage of weekly sales
- View all employees, one employee by ID, or search by employee type or last name
- Payroll report with a weekly total, staff directory, and individual paystubs
- Input checking: blank names, negative pay values, and commission rates outside 0% to 100% are rejected
- The menu repeats until the user chooses to quit

## How to Run

You need the [.NET 6 SDK](https://dotnet.microsoft.com/download) or newer and an internet connection the first time (to download the SQLite package).

```
git clone https://github.com/torrentzip/InkwellStaffManager.git
cd InkwellStaffManager
dotnet run
```

The first run creates `inkwell.db` in the project folder and saves five sample employees. Delete that file to reset the data.

## Menu

| Option | What it does |
|--------|--------------|
| 1 | View all employees |
| 2 | View one employee by ID |
| 3 | Search employees by type or last name |
| 4 | Add an employee |
| 5 | Update an employee (press Enter to keep a value) |
| 6 | Remove an employee (asks for confirmation) |
| 7 | Run the payroll report |
| 8 | Show the staff directory |
| 9 | Show a paystub for one employee |
| 0 | Quit |

## Object-Oriented Design

| Concept | Where it is used |
|---------|------------------|
| Abstract class | `Employee` (abstract pay methods, duties, and a finished `GetPaystub` method) and `Report` (one print layout shared by every report) |
| Inheritance | `ShopManager`, `Apprentice`, and `TattooArtist` extend `Employee`; `PayrollReport` and `StaffDirectoryReport` extend `Report` |
| Interface | `IPayable` defines what anything that can be paid must do; `Employee` implements it |
| Polymorphism | `PayrollReport` works with a list of `IPayable` and calls the same methods on every employee, and each type answers with its own pay rule |
| Composition | Every `Employee` has a `ContactInfo` object |
| Constructors | Multiple chained constructors in every class (`: this(...)` and `: base(...)`), plus a copy constructor in `ContactInfo` |
| Access specifiers | Private fields and helpers, protected members shared with derived classes, and public members only where other classes need them |
| Database access | `EmployeeRepository` is the only class that runs SQL, and it uses parameterized queries |

## Project Structure

| File | Purpose |
|------|---------|
| `Program.cs` | Welcome message, menu loop, and user input |
| `EmployeeRepository.cs` | SQLite database: create table, add, read, search, update, delete |
| `Employee.cs` | Abstract base class for all employees |
| `ShopManager.cs`, `Apprentice.cs`, `TattooArtist.cs` | The three employee types |
| `ContactInfo.cs` | Phone, email, and city (composition) |
| `IPayable.cs` | Interface for anything that can be paid |
| `Report.cs`, `PayrollReport.cs`, `StaffDirectoryReport.cs` | Abstract report class and the two reports |

## Database

One table, `Employees`, holds all three employee types. Columns that do not apply to a type (for example `annual_salary` for an Apprentice) are left NULL.

| Column | Used by |
|--------|---------|
| id, employee_type, first_name, last_name, phone, email, city | All employees |
| annual_salary | Shop Manager |
| hourly_rate, hours_worked | Apprentice |
| weekly_sales, commission_rate | Tattoo Artist |

---

# Project Name: Inkwell Staff Manager

## Project Description
Inkwell Staff Manager is a C# console application for managing the employees of a tattoo studio. It stores employees in a SQLite database and supports adding, viewing, searching, updating, and removing them. It works out weekly pay for salaried, hourly, and commission employees and prints payroll reports, a staff directory, and paystubs. The project demonstrates object-oriented programming with abstraction, inheritance, interfaces, polymorphism, composition, constructors, and access specifiers.

## Project Tasks
- **Task 1: Plan the user interaction**
  - Choose the project and employee types
  - Write the user interaction document
  - Build the first demo with inheritance and composition
- **Task 2: Design the application**
  - Write the software design document with a UML class diagram
  - Add the IPayable interface and demonstrate polymorphism with a payroll report
- **Task 3: Implement the classes**
  - Add abstract classes and methods, multiple constructors, and proper access specifiers
  - Add input checking to the constructors and properties
- **Task 4: Add the database**
  - Store employees in SQLite using the Microsoft.Data.Sqlite package
  - Implement Create, Read, Update, and Delete operations with parameterized queries
- **Task 5: Finalize and deliver**
  - Combine everything into one application with a clean project name
  - Write the README, record a demo video, and tag the final release on GitHub

## Project Skills Learned
- Object-oriented design with abstract classes, interfaces, inheritance, and composition
- Polymorphism and constructor chaining in C#
- Choosing the right access specifier (public, protected, private)
- Working with a SQLite database and CRUD operations from C#
- Using parameterized queries to prevent SQL injection
- Version control with Git and GitHub, including releases and tags
- Writing project documentation

## Language Used
- **C# (.NET 6)**: Used for the whole application, with SQLite (via Microsoft.Data.Sqlite) for data storage.

## Development Process Used
- **Iterative development**: The project was built in weekly phases, each one adding to the last (user interaction, design, implementation, database, final delivery) and tagged on GitHub.

## Link to Project
[Inkwell Staff Manager Repository](https://github.com/torrentzip/InkwellStaffManager)
