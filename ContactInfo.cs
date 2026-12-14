// Torren Moore
// Date: 12/13/2026
// Inkwell Staff Manager - Final Project
// File: ContactInfo.cs
// Purpose: ContactInfo stores an employee's phone, email, and city. It is used
//          for composition (every Employee has a ContactInfo). In Week 3 it
//          demonstrates MULTIPLE CONSTRUCTORS (default, partial, full, and
//          copy) and ACCESS SPECIFIERS (private fields and a private helper).

using System;

/// <summary>
/// ContactInfo is a small helper class used for COMPOSITION.
/// Every Employee "has a" ContactInfo object inside it.
/// </summary>
public class ContactInfo
{
    // ACCESS SPECIFIER: private fields. Only this class can touch them, so the
    // rest of the program has to go through the properties below.
    private string phone;
    private string email;
    private string city;

    // CONSTRUCTOR 1 (full): sets every value. The other constructors below
    // call this one using ": this(...)" so the setup code is written only once.
    public ContactInfo(string phone, string email, string city)
    {
        this.phone = RequireText(phone, "Phone");
        this.email = RequireText(email, "Email");
        this.city = RequireText(city, "City");
    }

    // CONSTRUCTOR 2 (default, no parameters): used when nothing is known yet.
    public ContactInfo() : this("N/A", "N/A", "N/A")
    {
    }

    // CONSTRUCTOR 3 (partial): phone and email only, city is filled in later.
    public ContactInfo(string phone, string email) : this(phone, email, "Unknown")
    {
    }

    // CONSTRUCTOR 4 (copy): builds a new ContactInfo from an existing one.
    // It can read other.phone directly because it is inside the same class.
    public ContactInfo(ContactInfo other) : this(other.phone, other.email, other.city)
    {
    }

    // ACCESS SPECIFIER: public properties give controlled access. The setters
    // run the private RequireText check, so blank values can't get in.
    public string Phone
    {
        get { return phone; }
        set { phone = RequireText(value, "Phone"); }
    }

    public string Email
    {
        get { return email; }
        set { email = RequireText(value, "Email"); }
    }

    public string City
    {
        get { return city; }
        set { city = RequireText(value, "City"); }
    }

    // ACCESS SPECIFIER: private helper. Only ContactInfo itself needs to check
    // for blank text, so nothing outside this class can call it.
    private static string RequireText(string value, string label)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException(label + " cannot be blank.");
        }
        return value.Trim();
    }

    // Text shown whenever the contact info is printed
    public override string ToString()
    {
        return phone + " | " + email + " | " + city;
    }
}
