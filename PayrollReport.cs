// Torren Moore
// Date: 12/13/2026
// Inkwell Staff Manager - Final Project
// File: PayrollReport.cs
// Purpose: PayrollReport builds and prints the weekly payroll. It extends the
//          abstract Report class (ABSTRACTION) and only knows about the
//          IPayable interface, so it can total the pay for any mix of employee
//          types (POLYMORPHISM). Its list is private and its helper methods
//          are protected, which are ACCESS SPECIFIER examples.

using System;
using System.Collections.Generic;

public class PayrollReport : Report
{
    // ACCESS SPECIFIER: private. The list is hidden so the only way to change
    // it is through Add.
    private List<IPayable> payables = new List<IPayable>();

    // Accepts anything that implements IPayable
    public void Add(IPayable payable)
    {
        payables.Add(payable);
    }

    // Adds up the weekly pay for everyone on the report
    public decimal GetTotal()
    {
        decimal total = 0m;
        foreach (IPayable payable in payables)
        {
            // POLYMORPHISM: same call, different version for each employee type
            total += payable.CalculateWeeklyPay();
        }
        return total;
    }

    // ABSTRACTION: fills in the abstract Title from Report
    protected override string Title
    {
        get { return "WEEKLY PAYROLL REPORT"; }
    }

    // ABSTRACTION: fills in the abstract PrintBody from Report
    protected override void PrintBody()
    {
        foreach (IPayable payable in payables)
        {
            Console.WriteLine(payable.PayeeName + ": "
                + payable.CalculateWeeklyPay().ToString("C"));
            Console.WriteLine("    " + payable.GetPayDetails());
        }
    }

    // Replaces the default footer: the dashes from Report, then the total
    protected override void PrintFooter()
    {
        base.PrintFooter();
        Console.WriteLine("Total weekly payroll: " + GetTotal().ToString("C"));
    }
}
