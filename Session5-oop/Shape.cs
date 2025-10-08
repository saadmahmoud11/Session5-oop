namespace Session5_oop;

public class Shape
{

    public decimal Width { get; set; }
    public decimal Height { get; set; }

    public Shape(decimal width, decimal height)
    {
        Width = width;
        Height = height;
    }
    public virtual decimal Area()
    {
        return Width * Height;
    }

}
