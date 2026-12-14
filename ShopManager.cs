// Torren Moore
// Date: 12/13/2026
// Inkwell Staff Manager - Final Project
// File: ShopManager.cs
// Purpose: ShopManager is a salaried employee. In Week 3 it demonstrates
//          overriding the abstract members of Employee (ABSTRACTION), three
//          CONSTRUCTORS that chain to each other, and ACCESS SPECIFIERS
//          (private fields and constants, protected helpers used from Employee).

using System;

/// <summary>
/// ShopManager is a SALARIED employee. It inherits from Employee.
/// </summary>
public class ShopManager : Employee
{
    // ACCESS SPECIFIER: private. Only ShopManager needs this starting salary.
    private const decimal DefaultStartingSalary = 52000m;

    private decimal annualSalary;

    // CONSTRUCTOR 1 (full): passes the shared values up to the Employee
    // constructor with ": base(...)" and then sets the salary.
    public ShopManager(int id, string firstName, string lastName,
        ContactInfo contact, decimal annualSalary)
        : base(id, firstName, lastName, contact)
    {
        RequireNotNegative(annualSalary, "Annual salary"); // protected helper from Employee
        this.annualSalary = annualSalary;
    }

    // CONSTRUCTOR 2 (overload): no contact info yet. Calls constructor 1 with
    // ": this(...)" and an empty ContactInfo.
    public ShopManager(int id, string firstName, string lastName, decimal annualSalary)
        : this(id, firstName, lastName, new ContactInfo(), annualSalary)
    {
    }

    // CONSTRUCTOR 3 (overload): no salary given, so the starting salary is used.
    public ShopManager(int id, string firstName, string lastName, ContactInfo contact)
        : this(id, firstName, lastName, contact, DefaultStartingSalary)
    {
    }

    public decimal AnnualSalary
    {
        get { return annualSalary; }
        set
        {
            RequireNotNegative(value, "Annual salary");
            annualSalary = value;
        }
    }

    // ABSTRACTION: overrides the abstract members from Employee
    public override string EmployeeType
    {
        get { return "Salaried"; }
    }

    // The yearly salary is split into 52 weeks (WeeksPerYear is protected in Employee)
    public override decimal CalculateWeeklyPay()
    {
        return RoundMoney(annualSalary / WeeksPerYear);
    }

    public override string GetPayDetails()
    {
        return "Salaried: " + annualSalary.ToString("C") + " per year divided by "
            + WeeksPerYear + " weeks";
    }

    public override string GetDuties()
    {
        return "Runs the front desk, schedules artists, orders supplies, and answers payroll questions.";
    }

    // ACCESS SPECIFIER: protected override. Still hidden from outside code.
    protected override string GetExtraDetails()
    {
        return "    Annual salary: " + annualSalary.ToString("C");
    }
}
