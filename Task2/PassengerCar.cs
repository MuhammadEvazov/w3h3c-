using System;

namespace Task2;

public class PassengerCar : Car
{
    public int Passengers { get; set; }

    public PassengerCar(string name, int speed, int wheels, int passengers)
        : base(name, speed, wheels)
    {
        Passengers = passengers;
    }

    public void ShowInfo()
    {
        Console.WriteLine(
            $"Passenger Car: {Name}, Speed: {MaxSpeed}, Passengers: {Passengers}");
    }
}

