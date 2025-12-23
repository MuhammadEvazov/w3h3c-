using System;

namespace Task2;

public class Transport
{
    public string Name { get; set; }
    public int MaxSpeed { get; set; }

    public Transport(string name, int maxSpeed)
    {
        Name = name;
        MaxSpeed = maxSpeed;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"Transport: {Name}, Max speed: {MaxSpeed} km/h");
    }
}
