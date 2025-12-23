using System;

namespace Task2;

public class Car : Transport
{
    public int Wheels { get; set; }

    public Car(string name, int maxSpeed, int wheels)
        : base(name, maxSpeed)
    {
        Wheels = wheels;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"Car: {Name}, Speed: {MaxSpeed}, Wheels: {Wheels}");
    }
}
