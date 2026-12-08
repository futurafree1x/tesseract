Console.CursorVisible = false;
var screen = new Screen(80, 24);

const double CameraDistance = 4;
double scale = screen.Height * 0.3;

// project every vertex once then join them up along the edges
var points = new (int X, int Y)[Shapes.CubeVertices.Length];
for (int i = 0; i < points.Length; i++)
{
    Vec3 projected = Projector.Perspective(Shapes.CubeVertices[i], CameraDistance);
    points[i] = Projector.ToScreen(projected, screen, scale);
}

screen.Clear();
foreach (var (a, b) in Shapes.CubeEdges)
    screen.DrawLine(points[a].X, points[a].Y, points[b].X, points[b].Y, '.');
screen.Render();

Console.ReadKey(intercept: true);   // wait for a key before exiting
Console.CursorVisible = true;