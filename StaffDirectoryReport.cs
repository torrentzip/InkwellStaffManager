// Torren Moore
// Date: 12/13/2026
// Inkwell Staff Manager - Final Project
// File: StaffDirectoryReport.cs
// Purpose: StaffDirectoryReport prints every employee's name, type, duties, and
//          contact info. It is a second class that extends the abstract Report
//          class, which shows how ABSTRACTION lets new reports reuse the same
//          layout. It has two CONSTRUCTORS and a private list.

using System;
using System.Collections.Generic;

public class StaffDirectoryReport : Report
{
    // ACCESS SPECIFIER: private
    private List<Employee> staff;

    // CONSTRUCTOR 1: starts with a copy of the staff list that was passed in.
    // Making a copy means later changes to the original list don't surprise us.
    public StaffDirectoryReport(IEnumerable<Employee> employees)
    {
        staff = new List<Employee>(employees);
    }

    // CONSTRUCTOR 2 (default): starts with an empty directory
    public StaffDirectoryReport()
    {
        staff = new List<Employee>();
    }

    // ABSTRACTION: fills in the abstract Title from Report
    protected override string Title
    {
        get { return "STAFF DIRECTORY"; }
    }

    // ABSTRACTION: fills in the abstract PrintBody from Report
    protected override void PrintBody()
    {
        foreach (Employee e in staff)
        {
            Console.WriteLine("[" + e.Id + "] " + e.FullName + " - " + e.EmployeeType);
            Console.WriteLine("    Duties:  " + e.GetDuties());
            Console.WriteLine("    Contact: " + e.Contact);
        }
    }

    // Replaces the default footer: the dashes from Report, then a head count
    protected override void PrintFooter()
    {
        base.PrintFooter();
        Console.WriteLine(staff.Count + " employees listed.");
    }
}
