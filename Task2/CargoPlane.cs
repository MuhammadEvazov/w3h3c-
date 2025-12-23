using System;

namespace Task2;

public class CargoPlane : Airplane
{
    public int LoadCapacity { get; set; }

    public CargoPlane(string name, int speed, int altitude, int capacity)
        : base(name, speed, altitude)
    {
        LoadCapacity = capacity;
    }

    public void ShowInfo()
    {
        Console.WriteLine(
            $"Cargo Plane: {Name}, Speed: {MaxSpeed}, Load: {LoadCapacity} kg");
    }
}
