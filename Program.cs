using System;

namespace SmartDeliveryManagementSystem;

/*
C# OOP ASSIGNMENT - OOP 02: SMART DELIVERY MANAGEMENT SYSTEM

PART 01 - THEORETICAL QUESTIONS

Q1(a) Difference between class and struct:
- A class is a reference type. A variable stores a reference to an object.
  Classes support inheritance and can contain reference-type behavior.
- A struct is a value type. Assigning it normally copies its value.
  Structs cannot inherit from another class or struct (but can implement interfaces).

Q1(b) Why are classes more suitable for large applications?
Classes support inheritance, polymorphism, and shared references. These features
help organize related objects, reuse behavior, and extend a system without
duplicating code. Structs are generally better for small value-like data.

Q2(a) Parent class: Shipment.
Q2(b) Child class: ExpressShipment.
Q2(c) ExpressShipment inherits the public/protected members of Shipment,
including TrackingCode, Description, Weight, DeliveryFee, Destination,
EstimatedCost, UpdateDeliveryFee(), and PrintShipment().
Q2(d) Inheritance centralizes common code in a base class. This reduces
duplication and makes maintenance and updates easier.
*/

/// <summary>
/// A value object representing a delivery address.
/// It remains a struct as required by the assignment.
/// </summary>
public struct DeliveryAddress
{
    public string City { get; set; }
    public string Street { get; set; }
    public string Country { get; set; }

    public DeliveryAddress(string city, string street, string country)
    {
        if (string.IsNullOrWhiteSpace(city))
            throw new ArgumentException("City cannot be empty.");
        if (string.IsNullOrWhiteSpace(street))
            throw new ArgumentException("Street cannot be empty.");
        if (string.IsNullOrWhiteSpace(country))
            throw new ArgumentException("Country cannot be empty.");

        City = city.Trim();
        Street = street.Trim();
        Country = country.Trim();
    }

    public override string ToString() => $"{Street}, {City}, {Country}";
}

/// <summary>
/// Base shipment class. Common shipment data and behavior live here.
/// </summary>
public class Shipment
{
    private string _trackingCode = string.Empty;
    private string _description = string.Empty;
    private decimal _weight;
    private decimal _deliveryFee;

    public string TrackingCode
    {
        get => _trackingCode;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Tracking code cannot be empty.");
            _trackingCode = value.Trim();
        }
    }

    public string Description
    {
        get => _description;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Description cannot be empty.");
            _description = value.Trim();
        }
    }

    public decimal Weight
    {
        get => _weight;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(Weight), "Weight must be greater than 0.");
            _weight = value;
        }
    }

    public decimal DeliveryFee
    {
        get => _deliveryFee;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(DeliveryFee), "Delivery fee cannot be negative.");
            _deliveryFee = value;
        }
    }

    public DeliveryAddress Destination { get; set; }

    // Constructor overloading: a full constructor and a shorter constructor.
    public Shipment(string trackingCode, string description, decimal weight,
        decimal deliveryFee, DeliveryAddress destination)
    {
        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }

    public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee)
        : this(trackingCode, description, weight, deliveryFee,
            new DeliveryAddress("Unknown", "Unknown", "Unknown"))
    {
    }

    public virtual decimal EstimatedCost => DeliveryFee + (Weight * 5m);

    public void UpdateDeliveryFee(decimal newFee) => DeliveryFee = newFee;

    public virtual void PrintShipment()
    {
        Console.WriteLine($"Tracking Code       : {TrackingCode}");
        Console.WriteLine($"Description         : {Description}");
        Console.WriteLine($"Weight              : {Weight:0.##} KG");
        Console.WriteLine($"Delivery Fee        : {DeliveryFee:0.##} EGP");
        Console.WriteLine($"Destination         : {Destination}");
        Console.WriteLine($"Estimated Cost      : {EstimatedCost:0.##} EGP");
    }
}

/// <summary>Standard shipment with no extra properties.</summary>
public class StandardShipment : Shipment
{
    public StandardShipment(string trackingCode, string description, decimal weight,
        decimal deliveryFee, DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }
}

/// <summary>Express shipment adds an extra fee to the estimated cost.</summary>
public class ExpressShipment : Shipment
{
    private decimal _extraFee;

    public decimal ExtraFee
    {
        get => _extraFee;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(ExtraFee), "Extra fee must be >= 0.");
            _extraFee = value;
        }
    }

    public override decimal EstimatedCost => DeliveryFee + (Weight * 5m) + ExtraFee;

    public ExpressShipment(string trackingCode, string description, decimal weight,
        decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        ExtraFee = extraFee;
    }

    public override void PrintShipment()
    {
        Console.WriteLine("Express Shipment");
        base.PrintShipment();
        Console.WriteLine($"Extra Fee           : {ExtraFee:0.##} EGP");
    }
}

/// <summary>International shipment adds country and customs fee.</summary>
public class InternationalShipment : Shipment
{
    private string _destinationCountry = string.Empty;
    private decimal _customsFee;

    public string DestinationCountry
    {
        get => _destinationCountry;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Destination country cannot be empty.");
            _destinationCountry = value.Trim();
        }
    }

    public decimal CustomsFee
    {
        get => _customsFee;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(CustomsFee), "Customs fee must be >= 0.");
            _customsFee = value;
        }
    }

    public override decimal EstimatedCost => DeliveryFee + (Weight * 5m) + CustomsFee;

    public InternationalShipment(string trackingCode, string description, decimal weight,
        decimal deliveryFee, DeliveryAddress destination, string destinationCountry,
        decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        DestinationCountry = destinationCountry;
        CustomsFee = customsFee;
    }

    public override void PrintShipment()
    {
        Console.WriteLine("International Shipment");
        base.PrintShipment();
        Console.WriteLine($"Destination Country : {DestinationCountry}");
        Console.WriteLine($"Customs Fee         : {CustomsFee:0.##} EGP");
    }
}

/// <summary>
/// Stores up to 20 shipments. The backing array is private.
/// Indexers support access by numeric position and tracking code.
/// </summary>
public class DeliveryCenter
{
    private readonly Shipment?[] _shipments = new Shipment?[20];
    private int _count;

    public string CenterName { get; set; }

    public DeliveryCenter(string centerName)
    {
        if (string.IsNullOrWhiteSpace(centerName))
            throw new ArgumentException("Center name cannot be empty.");
        CenterName = centerName.Trim();
    }

    // Indexer from Assignment 01: access by array position.
    public Shipment? this[int index]
    {
        get
        {
            if (index < 0 || index >= _count)
                throw new IndexOutOfRangeException("Shipment index is out of range.");
            return _shipments[index];
        }
    }

    // Indexer: search for a shipment using its tracking code.
    public Shipment? this[string trackingCode]
    {
        get
        {
            for (int i = 0; i < _count; i++)
            {
                if (_shipments[i]!.TrackingCode.Equals(trackingCode,
                    StringComparison.OrdinalIgnoreCase))
                    return _shipments[i];
            }
            return null;
        }
    }

    public bool AddShipment(Shipment shipment)
    {
        if (shipment is null || _count >= _shipments.Length)
            return false;

        // Prevent duplicate tracking codes.
        if (this[shipment.TrackingCode] is not null)
            return false;

        _shipments[_count++] = shipment;
        return true;
    }

    public bool RemoveShipment(string trackingCode)
    {
        for (int i = 0; i < _count; i++)
        {
            if (_shipments[i]!.TrackingCode.Equals(trackingCode,
                StringComparison.OrdinalIgnoreCase))
            {
                for (int j = i; j < _count - 1; j++)
                    _shipments[j] = _shipments[j + 1];

                _shipments[--_count] = null;
                return true;
            }
        }
        return false;
    }

    public void PrintAllShipments()
    {
        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine($"Delivery Center : {CenterName}");
        Console.WriteLine("========================================");

        if (_count == 0)
        {
            Console.WriteLine("No shipments stored.");
            return;
        }

        for (int i = 0; i < _count; i++)
        {
            Console.WriteLine();
            _shipments[i]!.PrintShipment();
            Console.WriteLine("----------------------------------------");
        }
    }
}

public static class Program
{
    public static void Main()
    {
        Console.WriteLine("SMART DELIVERY MANAGEMENT SYSTEM");
        string centerName = ReadText("Enter Delivery Center Name: ");
        var center = new DeliveryCenter(centerName);

        Console.WriteLine("\nEnter Standard Shipment data");
        StandardShipment standard = ReadStandardShipment();
        Console.WriteLine("\nEnter Express Shipment data");
        ExpressShipment express = ReadExpressShipment();
        Console.WriteLine("\nEnter International Shipment data");
        InternationalShipment international = ReadInternationalShipment();

        AddAndReport(center, standard);
        AddAndReport(center, express);
        AddAndReport(center, international);

        center.PrintAllShipments();

        Console.Write("\nEnter Tracking Code to Search: ");
        string searchCode = Console.ReadLine() ?? "";
        Shipment? found = center[searchCode];

        if (found is not null)
        {
            Console.WriteLine("\nShipment found:");
            found.PrintShipment();
        }
        else
        {
            Console.WriteLine("Shipment not found.");
        }

        Console.Write("\nEnter Tracking Code to Remove: ");
        string removeCode = Console.ReadLine() ?? "";

        Console.WriteLine(center.RemoveShipment(removeCode)
            ? "Shipment Removed Successfully."
            : "Shipment was not found.");

        Console.WriteLine("\nRemaining Shipments");
        center.PrintAllShipments();

        Console.WriteLine("\nPress Enter to exit.");
        Console.ReadLine();
    }

    private static void AddAndReport(DeliveryCenter center, Shipment shipment)
    {
        Console.WriteLine(center.AddShipment(shipment)
            ? "Shipment Added Successfully."
            : "Could not add shipment (duplicate code or center is full).");
    }

    private static StandardShipment ReadStandardShipment()
    {
        ReadCommon(out string code, out string description, out decimal weight,
            out decimal fee, out DeliveryAddress address);
        return new StandardShipment(code, description, weight, fee, address);
    }

    private static ExpressShipment ReadExpressShipment()
    {
        ReadCommon(out string code, out string description, out decimal weight,
            out decimal fee, out DeliveryAddress address);
        decimal extraFee = ReadDecimal("Extra Fee (EGP): ", 0);
        return new ExpressShipment(code, description, weight, fee, address, extraFee);
    }

    private static InternationalShipment ReadInternationalShipment()
    {
        ReadCommon(out string code, out string description, out decimal weight,
            out decimal fee, out DeliveryAddress address);
        string country = ReadText("Destination Country: ");
        decimal customsFee = ReadDecimal("Customs Fee (EGP): ", 0);
        return new InternationalShipment(code, description, weight, fee, address,
            country, customsFee);
    }

    private static void ReadCommon(out string code, out string description,
        out decimal weight, out decimal fee, out DeliveryAddress address)
    {
        code = ReadText("Tracking Code: ");
        description = ReadText("Description: ");
        weight = ReadDecimal("Weight (KG): ", 0.01m);
        fee = ReadDecimal("Delivery Fee (EGP): ", 0);
        string street = ReadText("Street: ");
        string city = ReadText("City: ");
        string country = ReadText("Address Country: ");
        address = new DeliveryAddress(city, street, country);
    }

    private static string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? value = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(value))
                return value.Trim();
            Console.WriteLine("Value cannot be empty. Try again.");
        }
    }

    private static decimal ReadDecimal(string prompt, decimal minimum)
    {
        while (true)
        {
            Console.Write(prompt);
            if (decimal.TryParse(Console.ReadLine(), out decimal value) && value >= minimum)
                return value;

            Console.WriteLine($"Enter a valid number greater than or equal to {minimum}.");
        }
    }
}
