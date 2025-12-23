using System;

namespace Task1;

public class Computer
{
    public int Ram {get; set;}

    public int Storage {get; set;}

    public bool Keyboard {get; set;}

    public Computer(int ram, int storage, bool keyboard)
    {
        Ram = ram;
        Storage = storage;
        Keyboard = keyboard;
    }

    public void AddRam(int ram)
    {
        Ram += ram;
    }

    public void AddStorage(int storage)
    {
        Storage += storage;
    }

    

}
