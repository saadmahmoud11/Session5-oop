using Session5_oop.Interfaces;

namespace Session5_oop;

public class Rectangle : IRectangle
{
    public decimal Length { get; set; }
    public decimal Width { get; set; }
    public decimal Area {
        get
        {
            return Length * Width;
        }
        set { } }

    public void DisplayShapeInfo()
    {
        Console.WriteLine($"Length = {Length} , Width = {Width} , Area = {Area}");
    }
}
