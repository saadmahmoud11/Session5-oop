using Session5_oop.Interfaces;

namespace Session5_oop;

public class Rectangle1 : Shape, IHasArea
{
    public Rectangle1(decimal width, decimal height) : base(width, height)
    {
    }
    public override decimal Area()
    {
        return Width * Height;
    }

    public void Description()
    {
        Console.WriteLine($"This is a Rectangle with width = {Width} and height = {Height}");
    }
}
