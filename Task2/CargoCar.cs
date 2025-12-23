using System;

namespace Task2;

public class CargoCar : Car
{
    public int LoadCapacity { get; set; }

    public CargoCar(string name, int speed, int wheels, int capacity)
        : base(name, speed, wheels)
    {
        LoadCapacity = capacity;
    }

    public void ShowInfo()
    {
        Console.WriteLine(
            $"Cargo Car: {Name}, Speed: {MaxSpeed}, Load: {LoadCapacity} kg");
    }
}

