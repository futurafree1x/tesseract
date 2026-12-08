/// <summary>
/// turn 3D points into positions on the screen
/// </summary>
static class Projector
{
    public static Vec3 Perspective(Vec3 p, double cameraDistance)
    {
        double f = cameraDistance / (cameraDistance - p.Z);
        return new Vec3(p.X * f, p.Y * f, p.Z);
    }

    public static Vec3 Perspective(Vec4 p, double cameraDistance)
    {
        double f = cameraDistance / (cameraDistance - p.W);
        return new Vec3(p.X * f, p.Y * f, p.Z * f);
    }

    public const double CharAspect = 2.0;

    /// <summary>
    /// maps projected coordinates to a screen cell, with (0, 0) at the centre
    /// </summary>
    public static (int X, int Y) ToScreen(Vec3 p, Screen screen, double scale)
    {
        int x = (int)Math.Round(screen.Width / 2.0 + p.X * scale * CharAspect);
        int y = (int)Math.Round(screen.Height / 2.0 - p.Y * scale);   // screen y grows downwards
        return (x, y);
    }
}
