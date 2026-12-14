// Torren Moore
// Date: 12/13/2026
// Inkwell Staff Manager - Final Project
// File: IPayable.cs
// Purpose: IPayable is an INTERFACE. It defines what anything that can be
//          paid must be able to do. The payroll report only needs to know
//          this much, so it works with any class that implements IPayable.

using System;

/// <summary>
/// INTERFACE DEMONSTRATION: IPayable lists the members a class must provide
/// but contains no code of its own. Employee implements this interface.
/// </summary>
public interface IPayable
{
    // The name to show on the payroll report
    string PayeeName { get; }

    // How much this payee earns in one week
    decimal CalculateWeeklyPay();

    // A short sentence explaining how the weekly pay was figured
    string GetPayDetails();
}
