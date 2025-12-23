using Task2;


var transports = new List<Transport>()
    {
        new PassengerCar("Toyota", 180, 4, 5),
        new CargoCar("Volvo", 140, 6, 10000),
        new PassengerPlane("Boeing", 900, 10000, 180),
        new CargoPlane("Antonov", 750, 9000, 20000),
        new Train("Express", 300, 12)
    };

foreach (var t in transports)
{
    t.ShowInfo();
}
