using System;

namespace Task2;

public class Train : Transport
{
    public int Carriages { get; set; }

    public Train(string name, int maxSpeed, int carriages)
        : base(name, maxSpeed)
    {
        Carriages = carriages;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"Train: {Name}, Speed: {MaxSpeed}, Carriages: {Carriages}");
    }
}
