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
}
