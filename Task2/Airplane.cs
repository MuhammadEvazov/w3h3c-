using System;

namespace Task2;

public class Airplane : Transport
{
    public int MaxAltitude { get; set; }

    public Airplane(string name, int maxSpeed, int altitude)
        : base(name, maxSpeed)
    {
        MaxAltitude = altitude;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"Airplane: {Name}, Speed: {MaxSpeed}, Altitude: {MaxAltitude}");
    }
}

