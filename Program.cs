Console.CursorVisible = false;
var screen = new Screen(80, 24);

const double CameraDistance = 4;
double scale = screen.Height * 0.22;
var points = new (int X, int Y)[Shapes.CubeVertices.Length];
double t = 0;

while (!Console.KeyAvailable)
{
    for (int i = 0; i < points.Length; i++)
    {
        Vec3 p = Shapes.CubeVertices[i];
        p = Rotation.RotateXZ(p, t);
        p = Rotation.RotateYZ(p, t * 0.7);
        Vec3 projected = Projector.Perspective(p, CameraDistance);
        points[i] = Projector.ToScreen(projected, screen, scale);
    }

    screen.Clear();
    foreach (var (a, b) in Shapes.CubeEdges)
        screen.DrawLine(points[a].X, points[a].Y, points[b].X, points[b].Y, '#');
    screen.Render();

    Thread.Sleep(30);
    t += 0.03;
}

Console.CursorVisible = true;