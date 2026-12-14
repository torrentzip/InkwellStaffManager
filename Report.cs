// Torren Moore
// Date: 12/13/2026
// Inkwell Staff Manager - Final Project
// File: Report.cs
// Purpose: Report is an abstract base class for every printed report in the
//          Staff Manager. It demonstrates ABSTRACTION a second time (apart from
//          Employee and IPayable): the layout of a report is written once here,
//          and each kind of report only supplies its own title and body.

using System;

/// <summary>
/// ABSTRACTION: every report has a title, a body, and a footer line. Report
/// writes the steps in order (Print) and leaves the details to the derived
/// classes. Adding a new report later means adding one small class, with no
/// changes to this one.
/// </summary>
public abstract class Report
{
    // ACCESS SPECIFIER: protected abstract. Derived classes MUST provide these,
    // but only Print (below) calls them, so outside code never sees them.
    protected abstract string Title { get; }

    protected abstract void PrintBody();

    // ACCESS SPECIFIER: protected virtual. Derived classes MAY replace the
    // footer, but they get a working one if they don't.
    protected virtual void PrintFooter()
    {
        Console.WriteLine(new string('-', 31));
    }

    // ACCESS SPECIFIER: public. This is the only method the rest of the
    // program needs. It runs the same steps in the same order for every report.
    public void Print()
    {
        Console.WriteLine("----- " + Title + " -----");
        PrintBody();
        PrintFooter();
    }
}
