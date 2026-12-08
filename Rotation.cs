/// <summary>
/// every rotation here is a rotation in a plane - two coordinates turn around each other and the rest stay put
/// </summary>
static class Rotation
{
    /// <summary>
    /// Rotates the pair (a, b) by angle radians, the usual 2D rotation 
    /// </summary>
    public static (double, double) Rotate(double a, double b, double angle)
    {
        double c = Math.Cos(angle), s = Math.Sin(angle);
        return (a * c - b * s, a * s + b * c);
    }

    public static Vec3 RotateXZ(Vec3 p, double angle)
    {
        var (x, z) = Rotate(p.X, p.Z, angle);
        return p with { X = x, Z = z };
    }

    public static Vec3 RotateYZ(Vec3 p, double angle)
    {
        var (y, z) = Rotate(p.Y, p.Z, angle);
        return p with { Y = y, Z = z };
    }

    /// <summary>
    /// rotate a 4D point in one of the six planes
    /// planes that involve W are the ones that make the tesseract seem to turn inside out
    /// </summary>
    public static Vec4 Rotate(Vec4 p, Plane plane, double angle)
    {
        switch (plane)
        {
            case Plane.XY: { var (x, y) = Rotate(p.X, p.Y, angle); return p with { X = x, Y = y }; }
            case Plane.XZ: { var (x, z) = Rotate(p.X, p.Z, angle); return p with { X = x, Z = z }; }
            case Plane.XW: { var (x, w) = Rotate(p.X, p.W, angle); return p with { X = x, W = w }; }
            case Plane.YZ: { var (y, z) = Rotate(p.Y, p.Z, angle); return p with { Y = y, Z = z }; }
            case Plane.YW: { var (y, w) = Rotate(p.Y, p.W, angle); return p with { Y = y, W = w }; }
            case Plane.ZW: { var (z, w) = Rotate(p.Z, p.W, angle); return p with { Z = z, W = w }; }
            default: throw new ArgumentOutOfRangeException(nameof(plane));
        }
    }
}

enum Plane { XY, XZ, XW, YZ, YW, ZW }
