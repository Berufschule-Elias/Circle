namespace Circle;

public class Quader : IObjekt3D
{
    public Quader(double length, double width, double height)
    {
        Length = length;
        Width = width;
        Height = height;
    }

    public double Length { get; }
    public double Width { get; }
    public double Height { get; }

    public double CalculateVolume()
    {
        return Length * Width * Height;
    }

    public double CalculateSurfaceArea()
    {
        return 2 * (Length * Width + Length * Height + Width * Height);
    }
}