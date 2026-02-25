using System.Diagnostics;
using System.Net.Cache;

namespace G_NET_33_OOP01.NewFolder;

public class TicketClass
{
    public string Name { get; set; }
    public int Age { get; set; }
    public decimal Salary { get; set; }


    public TicketClass(string name, int age, decimal salary)
    {
        Name = name;
        Age = age;
        Salary = salary;
    }
    
}
public struct Struct1
{
    public string Name;
    public int Age;

}

public struct SeatLocation
{
    public char Row { get; }
    public int Number { get; }
    public SeatLocation(char row, int number)
    {
        if (!char.IsLetter(row))
            throw new ArgumentException("Row must be a letter!");
        if(number < 1)
            throw new ArgumentException("Number must be greater than 1!");

        Row = char.ToUpper(row);
        Number = number;
    }
    public override string ToString()
    {
        return ($"{Row}-{Number}");
    }
}
public enum TicketType
{
    Standard,
    VIP,
    IMAX,
}
public class TicketInfo
{
    public string MovieName { get; set; }
    public TicketType Type { get; set; }
    public SeatLocation Seat { get; set; }
    private double _price;

    
    public TicketInfo(string movieName, TicketType type, SeatLocation seat, double price)
    {
        MovieName = movieName;
        Type = type;
        Seat = seat;
        _price = price;
        
    }

    public TicketInfo(string movieName)
        :this(movieName, TicketType.Standard, new SeatLocation('A', 1), 50) 
    { 
    }

    public double CalcTotal(double taxPercent = 14)
    {
        return _price + (_price * taxPercent / 100);
    }

    public void ApplyDiscount(ref double discountAmount)
    {
        if (discountAmount > 0 && discountAmount <= _price)
        {
            _price -= discountAmount;
            discountAmount = 0;

        }
        else
        {
            Console.WriteLine("Invalid discount amount!");
        }
    }

    public string GetPriceInfo()
    {
        return $"Price: {_price}";
    }

    public void PrintTicketInfo(double taxPercent)
    {
        Console.WriteLine($"Moive Name: {MovieName}");
        Console.WriteLine($"Type: {Type}");
        Console.WriteLine($"Seat: {Seat.ToString()}");
        Console.WriteLine($"{GetPriceInfo()}");
        Console.WriteLine($"Total (14% tax): {CalcTotal(taxPercent)}");
    }
}