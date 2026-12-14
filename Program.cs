// Torren Moore
// Date: 12/13/2026
// Inkwell Staff Manager - Final Project
// File: Program.cs
// Purpose: Runs the Inkwell Studio Staff Manager. It shows a welcome message
//          and a menu that lets the user Create, Read, Update, and Delete
//          employees stored in a SQLite database, and run the payroll report,
//          staff directory, and paystub from the saved data. The menu repeats
//          until the user quits. It brings together every concept in the
//          project: Program only works with the abstract Employee type
//          (abstraction and inheritance), reports use the IPayable interface
//          (polymorphism), constructors check every new employee, and all
//          database code is kept private inside EmployeeRepository.

using System;
using System.Collections.Generic;

public class Program
{
    // ACCESS SPECIFIER: private static. Only Program uses the repository.
    private static EmployeeRepository repository = new EmployeeRepository();

    public static void Main(string[] args)
    {
        ShowWelcome();

        // Make sure the table exists and has sample data the first time
        repository.CreateTable();
        LoadSampleStaff();

        // Keep running until the user chooses to quit
        bool running = true;
        while (running)
        {
            ShowMenu();
            string choice = (Console.ReadLine() ?? "").Trim();
            Console.WriteLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        ShowAllStaff();
                        break;
                    case "2":
                        ShowOneEmployee();
                        break;
                    case "3":
                        SearchEmployees();
                        break;
                    case "4":
                        AddEmployee();
                        break;
                    case "5":
                        UpdateEmployee();
                        break;
                    case "6":
                        RemoveEmployee();
                        break;
                    case "7":
                        RunPayrollReport();
                        break;
                    case "8":
                        ShowStaffDirectory();
                        break;
                    case "9":
                        ShowPaystub();
                        break;
                    case "0":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Sorry, that is not a menu option. Please try again.");
                        break;
                }
            }
            catch (ArgumentException ex)
            {
                // The constructors and setters reject bad data with this error
                Console.WriteLine("That change was not saved. " + ex.Message);
            }

            Console.WriteLine();
        }

        Console.WriteLine("Thanks for using Inkwell Studio Staff Manager. Goodbye!");
    }

    // Shows the project week, title, name, and basic instructions
    private static void ShowWelcome()
    {
        Console.WriteLine("==================================================");
        Console.WriteLine(" FINAL PROJECT");
        Console.WriteLine(" Employee Management with C# and SQLite");
        Console.WriteLine(" Inkwell Studio Staff Manager");
        Console.WriteLine(" By Torren Moore");
        Console.WriteLine("==================================================");
        Console.WriteLine();
        Console.WriteLine("Welcome to Inkwell Studio! This program keeps the shop's");
        Console.WriteLine("employees in a SQLite database (inkwell.db), so everything");
        Console.WriteLine("you add, change, or remove is still there the next time you run it.");
        Console.WriteLine();
        Console.WriteLine("How to use it:");
        Console.WriteLine("  - Type the number of a menu option and press Enter.");
        Console.WriteLine("  - Choose 4 to add an employee, 5 to update one, or 6 to remove one.");
        Console.WriteLine("  - When updating, press Enter to keep the value shown in [brackets].");
        Console.WriteLine("  - Choose 0 at any time to quit.");
        Console.WriteLine();
    }

    private static void ShowMenu()
    {
        Console.WriteLine("----- MAIN MENU -----");
        Console.WriteLine("1. View all employees");
        Console.WriteLine("2. View one employee by ID");
        Console.WriteLine("3. Search employees (by type or last name)");
        Console.WriteLine("4. Add an employee");
        Console.WriteLine("5. Update an employee");
        Console.WriteLine("6. Remove an employee");
        Console.WriteLine("7. Run payroll report");
        Console.WriteLine("8. Show staff directory");
        Console.WriteLine("9. Show a paystub");
        Console.WriteLine("0. Quit");
        Console.Write("Enter your choice: ");
    }

    // ---------------------------------------------------------------
    // SAMPLE DATA
    // ---------------------------------------------------------------

    // If the database is empty (first run), saves five realistic employees.
    // CONSTRUCTORS: each one uses the full constructor of its class.
    // COMPOSITION: each one is given its own ContactInfo object.
    private static void LoadSampleStaff()
    {
        if (repository.Count() > 0)
        {
            return; // data is already saved from an earlier run
        }

        repository.Add(new ShopManager(
            1, "Dana", "Brooks",
            new ContactInfo("757-555-0101", "dana@inkwell.example", "Norfolk"),
            62400m));

        repository.Add(new Apprentice(
            2, "Marcus", "Reed",
            new ContactInfo("757-555-0102", "marcus@inkwell.example", "Chesapeake"),
            15m, 44m));

        repository.Add(new TattooArtist(
            3, "Priya", "Nair",
            new ContactInfo("757-555-0103", "priya@inkwell.example", "Virginia Beach"),
            2500m, 0.60m));

        repository.Add(new Apprentice(
            4, "Jamal", "Carter",
            new ContactInfo("757-555-0104", "jamal@inkwell.example", "Hampton"),
            16m, 32m));

        repository.Add(new TattooArtist(
            5, "Elena", "Ruiz",
            new ContactInfo("757-555-0105", "elena@inkwell.example", "Newport News"),
            3200m, 0.55m));

        Console.WriteLine("(First run: 5 sample employees were saved to the database.)");
        Console.WriteLine();
    }

    // ---------------------------------------------------------------
    // READ
    // ---------------------------------------------------------------

    private static void ShowAllStaff()
    {
        PrintTable(repository.GetAll());
    }

    // Asks for an ID and prints that employee's full details
    private static void ShowOneEmployee()
    {
        Employee e = AskForEmployee();
        if (e != null)
        {
            Console.WriteLine(e);
        }
    }

    // Search by employee type or by part of a last name
    private static void SearchEmployees()
    {
        Console.WriteLine("Search by:");
        Console.WriteLine("  1. Employee type");
        Console.WriteLine("  2. Last name");
        Console.Write("Enter your choice: ");
        string choice = (Console.ReadLine() ?? "").Trim();
        Console.WriteLine();

        if (choice == "1")
        {
            string type = AskForType();
            if (type != null)
            {
                PrintTable(repository.GetByType(type));
            }
        }
        else if (choice == "2")
        {
            string text = AskRequired("Enter all or part of the last name");
            Console.WriteLine();
            PrintTable(repository.SearchByLastName(text));
        }
        else
        {
            Console.WriteLine("Please choose 1 or 2.");
        }
    }

    // ---------------------------------------------------------------
    // CREATE
    // ---------------------------------------------------------------

    private static void AddEmployee()
    {
        string type = AskForType();
        if (type == null)
        {
            return;
        }

        string firstName = AskRequired("First name");
        string lastName = AskRequired("Last name");
        string phone = AskRequired("Phone");
        string email = AskRequired("Email");
        string city = AskRequired("City");

        // COMPOSITION + CONSTRUCTORS: the contact details go into a ContactInfo
        ContactInfo contact = new ContactInfo(phone, email, city);

        // The database picks the next free ID
        int id = repository.GetNextId();

        // ABSTRACTION: whichever type is built, it is stored as an Employee
        Employee employee;
        if (type == "Salaried")
        {
            decimal salary = AskDecimal("Annual salary");
            employee = new ShopManager(id, firstName, lastName, contact, salary);
        }
        else if (type == "Hourly")
        {
            decimal rate = AskDecimal("Hourly rate");
            decimal hours = AskDecimal("Hours worked this week");
            employee = new Apprentice(id, firstName, lastName, contact, rate, hours);
        }
        else
        {
            decimal sales = AskDecimal("Weekly sales");
            decimal percent = AskDecimal("Commission rate as a percent (for example 60)");
            employee = new TattooArtist(id, firstName, lastName, contact, sales, percent / 100m);
        }

        repository.Add(employee);
        Console.WriteLine();
        Console.WriteLine("Employee added:");
        Console.WriteLine(employee);
    }

    // ---------------------------------------------------------------
    // UPDATE
    // ---------------------------------------------------------------

    private static void UpdateEmployee()
    {
        Employee e = AskForEmployee();
        if (e == null)
        {
            return;
        }

        Console.WriteLine(e);
        Console.WriteLine();
        Console.WriteLine("Press Enter to keep the value shown in [brackets].");

        // The setters check each new value (a blank name throws an error that
        // Main catches), and nothing is saved until Update is called below.
        e.FirstName = AskKeepText("First name", e.FirstName);
        e.LastName = AskKeepText("Last name", e.LastName);
        e.Contact.Phone = AskKeepText("Phone", e.Contact.Phone);
        e.Contact.Email = AskKeepText("Email", e.Contact.Email);
        e.Contact.City = AskKeepText("City", e.Contact.City);

        // Each type has its own pay fields
        ShopManager manager = e as ShopManager;
        Apprentice apprentice = e as Apprentice;
        TattooArtist artist = e as TattooArtist;

        if (manager != null)
        {
            manager.AnnualSalary = AskKeepDecimal("Annual salary", manager.AnnualSalary);
        }
        if (apprentice != null)
        {
            apprentice.HourlyRate = AskKeepDecimal("Hourly rate", apprentice.HourlyRate);
            apprentice.HoursWorked = AskKeepDecimal("Hours worked", apprentice.HoursWorked);
        }
        if (artist != null)
        {
            artist.WeeklySales = AskKeepDecimal("Weekly sales", artist.WeeklySales);
            decimal percent = AskKeepDecimal("Commission rate (percent)", artist.CommissionRate * 100m);
            artist.CommissionRate = percent / 100m;
        }

        repository.Update(e);
        Console.WriteLine();
        Console.WriteLine("Employee updated:");
        Console.WriteLine(e);
    }

    // ---------------------------------------------------------------
    // DELETE
    // ---------------------------------------------------------------

    private static void RemoveEmployee()
    {
        Employee e = AskForEmployee();
        if (e == null)
        {
            return;
        }

        Console.WriteLine(e);
        Console.WriteLine();
        Console.Write("Are you sure you want to remove " + e.FullName + "? (y/n): ");
        string answer = (Console.ReadLine() ?? "").Trim().ToLower();
        Console.WriteLine();

        if (answer == "y")
        {
            repository.Delete(e.Id);
            Console.WriteLine(e.FullName + " was removed from the database.");
        }
        else
        {
            Console.WriteLine("Nothing was removed.");
        }
    }

    // ---------------------------------------------------------------
    // REPORTS (these now read from the database)
    // ---------------------------------------------------------------

    private static void RunPayrollReport()
    {
        PayrollReport report = new PayrollReport();

        // INTERFACE: each Employee is added as an IPayable
        foreach (Employee e in repository.GetAll())
        {
            report.Add(e);
        }

        // ABSTRACTION: Print comes from the abstract Report class
        report.Print();
    }

    private static void ShowStaffDirectory()
    {
        StaffDirectoryReport directory = new StaffDirectoryReport(repository.GetAll());
        directory.Print();
    }

    private static void ShowPaystub()
    {
        Employee e = AskForEmployee();
        if (e != null)
        {
            // ABSTRACTION: GetPaystub is written once in Employee
            Console.WriteLine(e.GetPaystub());
        }
    }

    // ---------------------------------------------------------------
    // PRIVATE HELPERS
    // ACCESS SPECIFIER: private static. Only Program uses these.
    // ---------------------------------------------------------------

    // Prints a list of employees in a table
    private static void PrintTable(List<Employee> employees)
    {
        if (employees.Count == 0)
        {
            Console.WriteLine("No employees found.");
            return;
        }

        Console.WriteLine("{0,-4}{1,-18}{2,-12}{3,12}", "ID", "Name", "Type", "Weekly Pay");
        Console.WriteLine(new string('-', 46));
        foreach (Employee e in employees)
        {
            // POLYMORPHISM: each object runs its own CalculateWeeklyPay
            Console.WriteLine("{0,-4}{1,-18}{2,-12}{3,12}",
                e.Id, e.FullName, e.EmployeeType, e.CalculateWeeklyPay().ToString("C"));
        }
        Console.WriteLine(new string('-', 46));
        Console.WriteLine(employees.Count + " employee(s) shown.");
    }

    // Asks for an ID and returns the matching employee from the database, or
    // null (after printing why) if there is no match
    private static Employee AskForEmployee()
    {
        Console.Write("Enter the employee ID: ");
        string input = (Console.ReadLine() ?? "").Trim();
        Console.WriteLine();

        int id;
        if (!int.TryParse(input, out id))
        {
            Console.WriteLine("Please enter a whole number for the ID.");
            return null;
        }

        Employee e = repository.GetById(id);
        if (e == null)
        {
            Console.WriteLine("No employee was found with ID " + id + ".");
        }
        return e;
    }

    // Asks which type of employee. Returns the type name, or null if invalid.
    private static string AskForType()
    {
        Console.WriteLine("Employee type:");
        Console.WriteLine("  1. Salaried (Shop Manager)");
        Console.WriteLine("  2. Hourly (Apprentice)");
        Console.WriteLine("  3. Commission (Tattoo Artist)");
        Console.Write("Enter your choice: ");
        string choice = (Console.ReadLine() ?? "").Trim();
        Console.WriteLine();

        if (choice == "1") { return "Salaried"; }
        if (choice == "2") { return "Hourly"; }
        if (choice == "3") { return "Commission"; }

        Console.WriteLine("Please choose 1, 2, or 3.");
        return null;
    }

    // Keeps asking until the user types something
    private static string AskRequired(string label)
    {
        while (true)
        {
            Console.Write(label + ": ");
            string input = (Console.ReadLine() ?? "").Trim();
            if (input != "")
            {
                return input;
            }
            Console.WriteLine("  This can't be blank. Please try again.");
        }
    }

    // Keeps asking until the user types a number
    private static decimal AskDecimal(string label)
    {
        while (true)
        {
            Console.Write(label + ": ");
            decimal value;
            if (decimal.TryParse((Console.ReadLine() ?? "").Trim(), out value))
            {
                return value;
            }
            Console.WriteLine("  Please enter a number, like 15 or 62400.50.");
        }
    }

    // Shows the current text in [brackets]. Enter keeps it.
    private static string AskKeepText(string label, string current)
    {
        Console.Write(label + " [" + current + "]: ");
        string input = (Console.ReadLine() ?? "").Trim();
        return input == "" ? current : input;
    }

    // Shows the current number in [brackets]. Enter keeps it.
    private static decimal AskKeepDecimal(string label, decimal current)
    {
        while (true)
        {
            Console.Write(label + " [" + current.ToString("0.##") + "]: ");
            string input = (Console.ReadLine() ?? "").Trim();
            if (input == "")
            {
                return current;
            }
            decimal value;
            if (decimal.TryParse(input, out value))
            {
                return value;
            }
            Console.WriteLine("  Please enter a number, or press Enter to keep the current one.");
        }
    }
}
