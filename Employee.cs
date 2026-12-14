// Torren Moore
// Date: 12/13/2026
// Inkwell Staff Manager - Final Project
// File: Employee.cs
// Purpose: Employee is the abstract base class for all studio employees. In
//          Week 3 it demonstrates ABSTRACTION (abstract properties and methods
//          that every employee type must provide, plus a finished method that
//          uses them), CONSTRUCTORS (protected constructors that chain with
//          ": this(...)"), and ACCESS SPECIFIERS (public, protected, private).

using System;

/// <summary>
/// Employee is the BASE class for ShopManager, Apprentice, and TattooArtist.
/// ABSTRACTION: it is abstract, so you can't create a plain Employee. It
/// defines WHAT every employee can do and leaves HOW to each derived class.
/// INTERFACE: Employee implements IPayable.
/// COMPOSITION: an Employee has a ContactInfo object.
/// </summary>
public abstract class Employee : IPayable
{
    // ACCESS SPECIFIER: protected. Derived classes need this number to work
    // out salaried pay, but code outside the Employee family does not.
    protected const int WeeksPerYear = 52;

    // ACCESS SPECIFIER: private fields. Not even the derived classes can touch
    // these directly. They must use the public properties.
    private int id;
    private string firstName;
    private string lastName;
    private ContactInfo contact; // composition: Employee "has a" ContactInfo

    // CONSTRUCTOR (full). ACCESS SPECIFIER: protected. Nobody can create a plain
    // Employee anyway because the class is abstract, so only the derived
    // classes should call this one (using ": base(...)"). Week 2 had this
    // marked public, which exposed more than necessary.
    protected Employee(int id, string firstName, string lastName, ContactInfo contact)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Employee ID must be a positive number.");
        }
        this.id = id;
        this.firstName = RequireText(firstName, "First name");
        this.lastName = RequireText(lastName, "Last name");
        // If no contact info is given, start with an empty default ContactInfo
        this.contact = (contact != null) ? contact : new ContactInfo();
    }

    // CONSTRUCTOR (overload, chained). Builds an employee with no contact info
    // yet by calling the full constructor above with ": this(...)".
    protected Employee(int id, string firstName, string lastName)
        : this(id, firstName, lastName, new ContactInfo())
    {
    }

    // ----- Public properties: needed by code outside the class -----

    // Read-only: an employee's ID should never change after it is created
    public int Id
    {
        get { return id; }
    }

    public string FirstName
    {
        get { return firstName; }
        set { firstName = RequireText(value, "First name"); }
    }

    public string LastName
    {
        get { return lastName; }
        set { lastName = RequireText(value, "Last name"); }
    }

    public string FullName
    {
        get { return firstName + " " + lastName; }
    }

    public ContactInfo Contact
    {
        get { return contact; }
        set
        {
            if (value == null)
            {
                throw new ArgumentException("Contact info cannot be null.");
            }
            contact = value;
        }
    }

    // INTERFACE: this property is required by IPayable
    public string PayeeName
    {
        get { return FullName; }
    }

    // ----- ABSTRACTION: members every derived class MUST provide -----

    // Each derived class must say what type it is (Salaried, Hourly, Commission)
    public abstract string EmployeeType { get; }

    // INTERFACE + ABSTRACTION: IPayable requires these two methods. They are
    // abstract here, so each derived class MUST override them with its own rule.
    public abstract decimal CalculateWeeklyPay();

    public abstract string GetPayDetails();

    // NEW IN WEEK 3 (abstract): a sentence about what this kind of employee
    // does at the studio. Every type has different duties.
    public abstract string GetDuties();

    // ACCESS SPECIFIER: protected abstract. Only ToString (below) calls this,
    // and each derived class fills in its own extra line. Outside code never
    // needs to call it, so it is not public.
    protected abstract string GetExtraDetails();

    // ----- Finished (concrete) methods that use the abstract ones -----

    // ABSTRACTION BENEFIT: this method is written ONCE here in the base class.
    // It works for every employee type because it only calls the abstract
    // methods, and each derived class supplies its own answers.
    public string GetPaystub()
    {
        return "----- PAYSTUB -----" + Environment.NewLine
            + "Employee: " + FullName + " (ID " + id + ")" + Environment.NewLine
            + "Role: " + EmployeeType + Environment.NewLine
            + "Duties: " + GetDuties() + Environment.NewLine
            + "How pay is figured: " + GetPayDetails() + Environment.NewLine
            + "Weekly pay: " + CalculateWeeklyPay().ToString("C");
    }

    // Text shown whenever an employee is printed. The last line comes from the
    // protected abstract GetExtraDetails method of the derived class.
    public override string ToString()
    {
        return "[" + id + "] " + FullName + " (" + EmployeeType + ")" + Environment.NewLine
            + "    Contact: " + contact + Environment.NewLine
            + "    Weekly pay: " + CalculateWeeklyPay().ToString("C") + Environment.NewLine
            + GetExtraDetails();
    }

    // ----- Helpers -----

    // ACCESS SPECIFIER: protected static. Derived classes use this to round
    // money to cents, so it is shared with them but hidden from everyone else.
    protected static decimal RoundMoney(decimal amount)
    {
        return Math.Round(amount, 2, MidpointRounding.AwayFromZero);
    }

    // ACCESS SPECIFIER: protected static. Shared check used by the derived
    // classes for salary, hourly rate, hours, and sales.
    protected static void RequireNotNegative(decimal value, string label)
    {
        if (value < 0)
        {
            throw new ArgumentException(label + " cannot be negative.");
        }
    }

    // ACCESS SPECIFIER: private static. Only Employee itself checks names, so
    // this helper is private. Week 2 had no check at all.
    private static string RequireText(string value, string label)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException(label + " cannot be blank.");
        }
        return value.Trim();
    }
}
