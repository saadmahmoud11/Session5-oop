using Session5_oop.Interfaces;
using System.Reflection.Metadata.Ecma335;

namespace Session5_oop;

internal class Circle : ICircle
{
    public decimal Radius { get; set; }
    public decimal Area { get 
        { return (decimal)Math.PI * Radius * Radius; }
        set { }
    }

    public void DisplayShapeInfo()
    {
        Console.WriteLine($"Radius = {Radius}, Area = {Area}");
    }
}
