namespace Circle._2D;

public class Rectangle : Base2DObjects, IObjekt2D
{
    private double _length;
    private double _width;

    public Rectangle(double length, double width)
    {
        Length = length;
        Width = width;
    }

    public double Length
    {
        get => _length;
        set
        {
            _length = value;
            CalculateArea();
            CalculateCircumference();
        }
    }

    public double Width
    {
        get => _width;
        set
        {
            _width = value;
            CalculateArea();
            CalculateCircumference();
        }
    }

    public double CalculateArea()
    {
        Area = Length * Width;
        return Area;
    }

    public double CalculateCircumference()
    {
        Circumference = 2 * (Length + Width);
        return Circumference;
    }
}