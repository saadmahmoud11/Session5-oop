using Session5_oop.Interfaces;

namespace Session5_oop;

public class Line1 : Shape, IHasLength
{
    public Line1(decimal length) : base(length, 0)
    {
    }
    public override decimal Area()
    {
        return 0;
    }

    public void Description()
    {
        Console.WriteLine($"This is a Line with length = {Width}");
    }

    public decimal Length()
    {
        return Width;
    }
}
