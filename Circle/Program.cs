using Circle._2D;

namespace Circle;

class Program
{
    static void Main(string[] args)
    {
        ICollection<IObjekt2D> shapes = new List<IObjekt2D>();
        shapes.Add(new _2D.Circle(2));
        shapes.Add(new Rectangle(3, 4));

        foreach (var shape in shapes)
        {
            Console.WriteLine($"Area: {shape.CalculateArea()} cm²");
            Console.WriteLine($"Circumference: {shape.CalculateCircumference()} cm");
        }

        var bodies = new List<IObjekt3D>();
        bodies.Add(new Wuerfel(3));
        bodies.Add(new Quader(2, 3, 4));

        foreach (var body in bodies)
        {
            Console.WriteLine($"Volume: {body.CalculateVolume()} cm³");
            Console.WriteLine($"Surface area: {body.CalculateSurfaceArea()} cm²");
        }
    }
}