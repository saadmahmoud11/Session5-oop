using Session5_oop.Interfaces;

namespace Session5_oop;

public class Circle1 : Shape, IHasArea
{
    public double Radius { get; set; }
    public Circle1(double radius) : base(0, 0)
    {
        Radius = radius;
    }
    public override decimal Area()
    {
        return (decimal)(Math.PI * Radius * Radius);

    }

    public void Description()
    {
        Console.WriteLine($"This is a Circle with radius = {Radius}");
    }
}
