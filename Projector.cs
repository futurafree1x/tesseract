/// <summary>
/// turn 4D to 3D to 2D to braille pixels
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

    public static (int X, int Y) ToPixels(Vec3 p, BrailleScreen screen, double scale)
    {
        int x = (int)Math.Round(screen.PixelWidth / 2.0 + p.X * scale);
        int y = (int)Math.Round(screen.PixelHeight / 2.0 - p.Y * scale);   // y grows downwards
        return (x, y);
    }
}
