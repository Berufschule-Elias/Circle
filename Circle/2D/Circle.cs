namespace Circle._2D;

public class Circle : Base2DObjects, IObjekt2D
{
    private double _radius;

    public Circle(double radius)
    {
        Radius = radius;
    }

    public double Radius
    {
        get => _radius;
        set
        {
            _radius = value;
            CalculateArea();
            CalculateCircumference();
        }
    }

    public double Diameter => 2 * Radius;

    public double CalculateArea()
    {
        Area = Math.Pow(Radius, 2) * Math.PI;
        return Area;
    }

    public double CalculateCircumference()
    {
        Circumference = 2 * Math.PI * Radius;
        return Circumference;
    }
}