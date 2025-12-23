using System;

namespace Task2;

public class PassengerPlane : Airplane
{
    public int Passengers { get; set; }

    public PassengerPlane(string name, int speed, int altitude, int passengers)
        : base(name, speed, altitude)
    {
        Passengers = passengers;
    }

    public void ShowInfo()
    {
        Console.WriteLine(
            $"Passenger Plane: {Name}, Speed: {MaxSpeed}, Passengers: {Passengers}");
    }
}

