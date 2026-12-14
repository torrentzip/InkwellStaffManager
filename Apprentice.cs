// Torren Moore
// Date: 12/13/2026
// Inkwell Staff Manager - Final Project
// File: Apprentice.cs
// Purpose: Apprentice is an hourly employee. In Week 3 it demonstrates
//          overriding the abstract members of Employee (ABSTRACTION), three
//          CONSTRUCTORS that chain to each other, and ACCESS SPECIFIERS (a
//          private helper method and private constants).

using System;

/// <summary>
/// Apprentice is an HOURLY employee. It inherits from Employee.
/// </summary>
public class Apprentice : Employee
{
    // ACCESS SPECIFIER: private constants. Only Apprentice needs the overtime
    // rules. Week 2 repeated these numbers in two methods.
    private const decimal OvertimeThreshold = 40m;
    private const decimal OvertimeMultiplier = 1.5m;
    private const decimal NewHireRate = 15m;

    private decimal hourlyRate;
    private decimal hoursWorked;

    // CONSTRUCTOR 1 (full)
    public Apprentice(int id, string firstName, string lastName,
        ContactInfo contact, decimal hourlyRate, decimal hoursWorked)
        : base(id, firstName, lastName, contact)
    {
        RequireNotNegative(hourlyRate, "Hourly rate");
        RequireNotNegative(hoursWorked, "Hours worked");
        this.hourlyRate = hourlyRate;
        this.hoursWorked = hoursWorked;
    }

    // CONSTRUCTOR 2 (overload): no hours yet, so it starts at 0 hours
    public Apprentice(int id, string firstName, string lastName,
        ContactInfo contact, decimal hourlyRate)
        : this(id, firstName, lastName, contact, hourlyRate, 0m)
    {
    }

    // CONSTRUCTOR 3 (overload): a brand new hire. Only the name is needed. It
    // gets an empty ContactInfo, the starting hourly rate, and 0 hours.
    public Apprentice(int id, string firstName, string lastName)
        : this(id, firstName, lastName, new ContactInfo(), NewHireRate, 0m)
    {
    }

    public decimal HourlyRate
    {
        get { return hourlyRate; }
        set
        {
            RequireNotNegative(value, "Hourly rate");
            hourlyRate = value;
        }
    }

    public decimal HoursWorked
    {
        get { return hoursWorked; }
        set
        {
            RequireNotNegative(value, "Hours worked");
            hoursWorked = value;
        }
    }

    // ABSTRACTION: overrides the abstract members from Employee
    public override string EmployeeType
    {
        get { return "Hourly"; }
    }

    // Time and a half for any hours over 40 in a week.
    public override decimal CalculateWeeklyPay()
    {
        decimal regularHours = hoursWorked - GetOvertimeHours();
        decimal overtimePay = GetOvertimeHours() * hourlyRate * OvertimeMultiplier;
        return RoundMoney((regularHours * hourlyRate) + overtimePay);
    }

    public override string GetPayDetails()
    {
        decimal overtimeHours = GetOvertimeHours();
        if (overtimeHours == 0)
        {
            return "Hourly: " + hoursWorked + " hours at " + hourlyRate.ToString("C");
        }
        decimal overtimeRate = hourlyRate * OvertimeMultiplier;
        return "Hourly: " + OvertimeThreshold + " regular hours at " + hourlyRate.ToString("C")
            + " + " + overtimeHours + " overtime hours at " + overtimeRate.ToString("C");
    }

    public override string GetDuties()
    {
        return "Preps stations, sterilizes equipment, practices on approved materials, and shadows an artist.";
    }

    // ACCESS SPECIFIER: protected override. Still hidden from outside code.
    protected override string GetExtraDetails()
    {
        return "    Rate: " + hourlyRate.ToString("C") + "/hr, Hours: " + hoursWorked;
    }

    // ACCESS SPECIFIER: private helper. Both pay methods above use it, but
    // nothing outside Apprentice has a reason to call it.
    private decimal GetOvertimeHours()
    {
        if (hoursWorked > OvertimeThreshold)
        {
            return hoursWorked - OvertimeThreshold;
        }
        return 0m;
    }
}
