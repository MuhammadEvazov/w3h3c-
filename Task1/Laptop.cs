using System;
using System.Threading.Channels;

namespace Task1;

public class Laptop : Computer
{
    public double Weight {get; set;}

    public Laptop(int ram, int storage, bool keyboard, double weight)
    : base(ram, storage, keyboard)
    {
        
        Weight = weight;
    }

    public bool WeightCheck(double weight)
    {
        
        if (weight < 600.00)
        {
            return false;
        }

        Weight = weight;
        return true;
    }
}
