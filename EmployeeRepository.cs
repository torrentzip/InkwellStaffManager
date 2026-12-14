// Torren Moore
// Date: 12/13/2026
// Inkwell Staff Manager - Final Project
// File: EmployeeRepository.cs
// Purpose: EmployeeRepository is the only class that talks to the SQLite
//          database. It performs all four CRUD operations (Create, Read,
//          Update, Delete) for employees. It demonstrates CONSTRUCTORS (two
//          that chain), ACCESS SPECIFIERS (public CRUD methods, private
//          helpers and fields), and ABSTRACTION (it works with the abstract
//          Employee type and rebuilds the correct derived class from each row).

using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

/// <summary>
/// Saves and loads employees using one SQLite table called Employees.
/// The rest of the program never writes SQL. It only calls the public
/// methods below, so the database details stay hidden inside this class.
/// </summary>
public class EmployeeRepository
{
    // ACCESS SPECIFIER: private const. The column list is only used inside this
    // class. The order matters because ReadEmployee reads the columns by number.
    private const string Columns =
        "id, employee_type, first_name, last_name, phone, email, city, " +
        "annual_salary, hourly_rate, hours_worked, weekly_sales, commission_rate";

    // ACCESS SPECIFIER: private field. Nothing outside the class needs to see it.
    private string connectionString;

    // CONSTRUCTOR 1: takes the name of the database file
    public EmployeeRepository(string databaseFile)
    {
        connectionString = "Data Source=" + databaseFile;
    }

    // CONSTRUCTOR 2 (default): uses the standard file name. It calls
    // constructor 1 with ": this(...)".
    public EmployeeRepository() : this("inkwell.db")
    {
    }

    // ---------------------------------------------------------------
    // SETUP
    // ---------------------------------------------------------------

    // Creates the Employees table the first time the program runs.
    // One table holds all three employee types. Columns that do not apply to
    // a type (for example annual_salary for an Apprentice) are left NULL.
    public void CreateTable()
    {
        string sql =
            "CREATE TABLE IF NOT EXISTS Employees (" +
            "  id INTEGER PRIMARY KEY," +
            "  employee_type TEXT NOT NULL CHECK (employee_type IN ('Salaried','Hourly','Commission'))," +
            "  first_name TEXT NOT NULL," +
            "  last_name TEXT NOT NULL," +
            "  phone TEXT NOT NULL," +
            "  email TEXT NOT NULL," +
            "  city TEXT NOT NULL," +
            "  annual_salary TEXT," +
            "  hourly_rate TEXT," +
            "  hours_worked TEXT," +
            "  weekly_sales TEXT," +
            "  commission_rate TEXT)";

        using (SqliteConnection connection = OpenConnection())
        using (SqliteCommand command = connection.CreateCommand())
        {
            command.CommandText = sql;
            command.ExecuteNonQuery();
        }
    }

    // How many employees are saved
    public int Count()
    {
        using (SqliteConnection connection = OpenConnection())
        using (SqliteCommand command = connection.CreateCommand())
        {
            command.CommandText = "SELECT COUNT(*) FROM Employees";
            return Convert.ToInt32(command.ExecuteScalar());
        }
    }

    // The next unused ID (one more than the biggest ID in the table)
    public int GetNextId()
    {
        using (SqliteConnection connection = OpenConnection())
        using (SqliteCommand command = connection.CreateCommand())
        {
            command.CommandText = "SELECT COALESCE(MAX(id), 0) + 1 FROM Employees";
            return Convert.ToInt32(command.ExecuteScalar());
        }
    }

    // ---------------------------------------------------------------
    // CREATE
    // ---------------------------------------------------------------

    // Adds a new employee row. The parameters (@id, @first, ...) are filled in
    // separately instead of being typed into the SQL text. That keeps user
    // input from being run as SQL (SQL injection).
    public void Add(Employee employee)
    {
        string sql =
            "INSERT INTO Employees (" + Columns + ") VALUES (" +
            "@id, @type, @first, @last, @phone, @email, @city, " +
            "@salary, @rate, @hours, @sales, @commission)";

        using (SqliteConnection connection = OpenConnection())
        using (SqliteCommand command = connection.CreateCommand())
        {
            command.CommandText = sql;
            FillParameters(command, employee);
            command.ExecuteNonQuery();
        }
    }

    // ---------------------------------------------------------------
    // READ
    // ---------------------------------------------------------------

    // Finds one employee by ID. Returns null if there is no match.
    public Employee GetById(int id)
    {
        using (SqliteConnection connection = OpenConnection())
        using (SqliteCommand command = connection.CreateCommand())
        {
            command.CommandText = "SELECT " + Columns + " FROM Employees WHERE id = @id";
            command.Parameters.AddWithValue("@id", id);
            List<Employee> found = ReadList(command);
            return found.Count > 0 ? found[0] : null;
        }
    }

    // Gets every employee, in ID order
    public List<Employee> GetAll()
    {
        using (SqliteConnection connection = OpenConnection())
        using (SqliteCommand command = connection.CreateCommand())
        {
            command.CommandText = "SELECT " + Columns + " FROM Employees ORDER BY id";
            return ReadList(command);
        }
    }

    // Search parameter 1: every employee of one type ("Salaried", "Hourly", or "Commission")
    public List<Employee> GetByType(string employeeType)
    {
        using (SqliteConnection connection = OpenConnection())
        using (SqliteCommand command = connection.CreateCommand())
        {
            command.CommandText = "SELECT " + Columns +
                " FROM Employees WHERE employee_type = @type ORDER BY id";
            command.Parameters.AddWithValue("@type", employeeType);
            return ReadList(command);
        }
    }

    // Search parameter 2: last names that contain the search text
    public List<Employee> SearchByLastName(string text)
    {
        using (SqliteConnection connection = OpenConnection())
        using (SqliteCommand command = connection.CreateCommand())
        {
            command.CommandText = "SELECT " + Columns +
                " FROM Employees WHERE last_name LIKE @text ORDER BY id";
            command.Parameters.AddWithValue("@text", "%" + text + "%");
            return ReadList(command);
        }
    }

    // ---------------------------------------------------------------
    // UPDATE
    // ---------------------------------------------------------------

    // Saves the changes made to an employee. Returns true if a row was updated.
    // The employee type and ID never change.
    public bool Update(Employee employee)
    {
        string sql =
            "UPDATE Employees SET first_name = @first, last_name = @last, " +
            "phone = @phone, email = @email, city = @city, " +
            "annual_salary = @salary, hourly_rate = @rate, hours_worked = @hours, " +
            "weekly_sales = @sales, commission_rate = @commission " +
            "WHERE id = @id";

        using (SqliteConnection connection = OpenConnection())
        using (SqliteCommand command = connection.CreateCommand())
        {
            command.CommandText = sql;
            FillParameters(command, employee);
            return command.ExecuteNonQuery() > 0;
        }
    }

    // ---------------------------------------------------------------
    // DELETE
    // ---------------------------------------------------------------

    // Removes an employee. Returns true if a row was deleted.
    public bool Delete(int id)
    {
        using (SqliteConnection connection = OpenConnection())
        using (SqliteCommand command = connection.CreateCommand())
        {
            command.CommandText = "DELETE FROM Employees WHERE id = @id";
            command.Parameters.AddWithValue("@id", id);
            return command.ExecuteNonQuery() > 0;
        }
    }

    // ---------------------------------------------------------------
    // PRIVATE HELPERS
    // ACCESS SPECIFIER: private. The rest of the program has no reason to call
    // these, so they are hidden. Only the public methods above use them.
    // ---------------------------------------------------------------

    // Opens a new connection to the database file
    private SqliteConnection OpenConnection()
    {
        SqliteConnection connection = new SqliteConnection(connectionString);
        connection.Open();
        return connection;
    }

    // Runs a SELECT command and turns every row into an Employee object
    private static List<Employee> ReadList(SqliteCommand command)
    {
        List<Employee> employees = new List<Employee>();
        using (SqliteDataReader reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                employees.Add(ReadEmployee(reader));
            }
        }
        return employees;
    }

    // ABSTRACTION + CONSTRUCTORS: the list is made of the abstract type
    // Employee, but each row is rebuilt as the correct derived class by calling
    // that class's full constructor. The constructor also re-checks the data.
    private static Employee ReadEmployee(SqliteDataReader reader)
    {
        int id = reader.GetInt32(0);
        string type = reader.GetString(1);
        string firstName = reader.GetString(2);
        string lastName = reader.GetString(3);

        // COMPOSITION: the phone, email, and city columns become a ContactInfo
        ContactInfo contact = new ContactInfo(
            reader.GetString(4), reader.GetString(5), reader.GetString(6));

        if (type == "Salaried")
        {
            return new ShopManager(id, firstName, lastName, contact,
                reader.GetDecimal(7));
        }
        if (type == "Hourly")
        {
            return new Apprentice(id, firstName, lastName, contact,
                reader.GetDecimal(8), reader.GetDecimal(9));
        }
        if (type == "Commission")
        {
            return new TattooArtist(id, firstName, lastName, contact,
                reader.GetDecimal(10), reader.GetDecimal(11));
        }
        throw new InvalidOperationException("Unknown employee type in the database: " + type);
    }

    // Fills in the @parameters for an INSERT or UPDATE. Values that do not
    // apply to this type of employee are saved as NULL.
    private static void FillParameters(SqliteCommand command, Employee employee)
    {
        object salary = DBNull.Value;
        object rate = DBNull.Value;
        object hours = DBNull.Value;
        object sales = DBNull.Value;
        object commission = DBNull.Value;

        // "as" gives back null when the employee is not that type
        ShopManager manager = employee as ShopManager;
        Apprentice apprentice = employee as Apprentice;
        TattooArtist artist = employee as TattooArtist;

        if (manager != null)
        {
            salary = manager.AnnualSalary;
        }
        if (apprentice != null)
        {
            rate = apprentice.HourlyRate;
            hours = apprentice.HoursWorked;
        }
        if (artist != null)
        {
            sales = artist.WeeklySales;
            commission = artist.CommissionRate;
        }

        command.Parameters.AddWithValue("@id", employee.Id);
        command.Parameters.AddWithValue("@type", employee.EmployeeType);
        command.Parameters.AddWithValue("@first", employee.FirstName);
        command.Parameters.AddWithValue("@last", employee.LastName);
        command.Parameters.AddWithValue("@phone", employee.Contact.Phone);
        command.Parameters.AddWithValue("@email", employee.Contact.Email);
        command.Parameters.AddWithValue("@city", employee.Contact.City);
        command.Parameters.AddWithValue("@salary", salary);
        command.Parameters.AddWithValue("@rate", rate);
        command.Parameters.AddWithValue("@hours", hours);
        command.Parameters.AddWithValue("@sales", sales);
        command.Parameters.AddWithValue("@commission", commission);
    }
}
