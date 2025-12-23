using Task1;


var computers = new List<Computer>()
{
    new Smartphone(8, 128, false, 23),
    new Smartphone(12, 512, false, 25),
    new Laptop(16, 512, true, 550),
    new Laptop(8, 128, true, 500)
};





foreach (var comp in computers)
{
    System.Console.WriteLine($"Ram: {comp.Ram}, Storage: {comp.Storage}, Keyboard: {comp.Keyboard}");
}





