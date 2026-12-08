Console.CursorVisible = false;
var screen = new Screen(Console.WindowWidth - 1, Console.WindowHeight);

const double CameraDistance4D = 3;
const double CameraDistance3D = 6;
double scale = Math.Min(screen.Height, screen.Width / Projector.CharAspect) * 0.17;
var points = new (int X, int Y)[Shapes.TesseractVertices.Length];
double t = 0;

while (!Console.KeyAvailable)
{
    for (int i = 0; i < points.Length; i++)
    {
        Vec4 p = Shapes.TesseractVertices[i];
        p = Rotation.Rotate(p, Plane.XW, t);
        p = Rotation.Rotate(p, Plane.YZ, t * 0.6);
        p = Rotation.Rotate(p, Plane.XZ, t * 0.3);

        Vec3 in3D = Projector.Perspective(p, CameraDistance4D);
        Vec3 in2D = Projector.Perspective(in3D, CameraDistance3D);
        points[i] = Projector.ToScreen(in2D, screen, scale);
    }

    screen.Clear();
    foreach (var (a, b) in Shapes.TesseractEdges)
        screen.DrawLine(points[a].X, points[a].Y, points[b].X, points[b].Y, '#');
    screen.Render();

    Thread.Sleep(30);
    t += 0.03;
}

Console.CursorVisible = true;