namespace Circle;

public class Wuerfel : IObjekt3D
{
    public Wuerfel(double edgeLength)
    {
        EdgeLength = edgeLength;
    }

    public double EdgeLength { get; }

    public double CalculateVolume()
    {
        return EdgeLength * EdgeLength * EdgeLength;
    }

    public double CalculateSurfaceArea()
    {
        return 6 * EdgeLength * EdgeLength;
    }
}