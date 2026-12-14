// Torren Moore
// Date: 12/13/2026
// Inkwell Staff Manager - Final Project
// File: TattooArtist.cs
// Purpose: TattooArtist is a commission employee. In Week 3 it demonstrates
//          overriding the abstract members of Employee (ABSTRACTION), three
//          CONSTRUCTORS that chain to each other, and ACCESS SPECIFIERS (a
//          private validation method and a private default rate).

using System;

/// <summary>
/// TattooArtist is a COMMISSION employee. It inherits from Employee.
/// </summary>
public class TattooArtist : Employee
{
    // ACCESS SPECIFIER: private. Only TattooArtist needs the default rate.
    private const decimal DefaultCommissionRate = 0.50m;

    private decimal weeklySales;
    private decimal commissionRate; // for example 0.60 means the artist keeps 60%

    // CONSTRUCTOR 1 (full)
    public TattooArtist(int id, string firstName, string lastName,
        ContactInfo contact, decimal weeklySales, decimal commissionRate)
        : base(id, firstName, lastName, contact)
    {
        RequireNotNegative(weeklySales, "Weekly sales");
        CheckRate(commissionRate);
        this.weeklySales = weeklySales;
        this.commissionRate = commissionRate;
    }

    // CONSTRUCTOR 2 (overload): no commission rate given, so the default is used
    public TattooArtist(int id, string firstName, string lastName,
        ContactInfo contact, decimal weeklySales)
        : this(id, firstName, lastName, contact, weeklySales, DefaultCommissionRate)
    {
    }

    // CONSTRUCTOR 3 (overload): a new artist with no sales yet and the default rate
    public TattooArtist(int id, string firstName, string lastName, ContactInfo contact)
        : this(id, firstName, lastName, contact, 0m, DefaultCommissionRate)
    {
    }

    public decimal WeeklySales
    {
        get { return weeklySales; }
        set
        {
            RequireNotNegative(value, "Weekly sales");
            weeklySales = value;
        }
    }

    public decimal CommissionRate
    {
        get { return commissionRate; }
        set
        {
            CheckRate(value);
            commissionRate = value;
        }
    }

    // ABSTRACTION: overrides the abstract members from Employee
    public override string EmployeeType
    {
        get { return "Commission"; }
    }

    // Pay is a percentage of the week's sales.
    public override decimal CalculateWeeklyPay()
    {
        return RoundMoney(weeklySales * commissionRate);
    }

    public override string GetPayDetails()
    {
        return "Commission: " + weeklySales.ToString("C") + " in sales x "
            + (commissionRate * 100).ToString("0.##") + "% commission";
    }

    public override string GetDuties()
    {
        return "Designs custom pieces, tattoos clients, and keeps a clean station and client records.";
    }

    // ACCESS SPECIFIER: protected override. Still hidden from outside code.
    protected override string GetExtraDetails()
    {
        return "    Weekly sales: " + weeklySales.ToString("C")
            + ", Commission rate: " + (commissionRate * 100).ToString("0.##") + "%";
    }

    // ACCESS SPECIFIER: private helper. A commission rate has to be between 0
    // and 1 (0% to 100%). Both the constructor and the property use this check,
    // and no other class needs it.
    private static void CheckRate(decimal rate)
    {
        if (rate < 0m || rate > 1m)
        {
            throw new ArgumentException("Commission rate must be between 0% and 100%.");
        }
    }
}
