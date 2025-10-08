using Session5_oop.Interfaces;

namespace Session5_oop;

public class Square1 : Shape, IHasArea
{
    public decimal Side { get; set; }
    public Square1(decimal side) : base(side, side)
    {
        Side = side;
    }
    public override decimal Area()
    {
        return Side * Side;
    }

    public void Description()
    {
        Console.WriteLine($"This is a Square with side = {Side}");
    }
}
