using System;

namespace Task1;

public class Smartphone : Computer
{
    public int NumberOfSelfies;

    public Smartphone(int ram, int storage, bool keyboard, int selfiers)
    : base(ram, storage, keyboard)
    {
        NumberOfSelfies = selfiers;
    }

    public int TakeSelfies(int selfies)
    {
        NumberOfSelfies += selfies;
        return NumberOfSelfies;
    }
}
