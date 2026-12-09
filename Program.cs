Console.OutputEncoding = System.Text.Encoding.UTF8;   // braille characters are Unicode
Console.CursorVisible = false;
var screen = new BrailleScreen(Console.WindowWidth - 1, Console.WindowHeight);   // fill the window

// The tesseract's vertices are at most 2 from the centre, so both cameras
// must be further away than that or the perspective divide blows up.
const double CameraDistance4D = 3;
const double CameraDistance3D = 6;
double scale = Math.Min(screen.PixelWidth, screen.PixelHeight) * 0.17;
var points = new (int X, int Y)[Shapes.TesseractVertices.Length];
var near = new bool[points.Length];
double t = 0;

while (!Console.KeyAvailable)   // run until any key is pressed
{
    // Rotate in 4D, squash 4D -> 3D, then 3D -> 2D.
    for (int i = 0; i < points.Length; i++)
    {
        Vec4 p = Shapes.TesseractVertices[i];
        p = Rotation.Rotate(p, Plane.XW, t);
        p = Rotation.Rotate(p, Plane.XZ, t * 0.3);

        Vec3 in3D = Projector.Perspective(p, CameraDistance4D);
        Vec3 in2D = Projector.Perspective(in3D, CameraDistance3D);
        points[i] = Projector.ToPixels(in2D, screen, scale);
        near[i] = p.W > 0;   // the half nearer the 4D camera
    }

    screen.Clear();

    // Solid edges where either end is near in W, dotted where both are far.
    foreach (var (a, b) in Shapes.TesseractEdges)
        screen.DrawLine(points[a].X, points[a].Y, points[b].X, points[b].Y,
                        near[a] || near[b] ? 1 : 3);

    // Corners: bigger dots for the near half.
    for (int i = 0; i < points.Length; i++)
        screen.DrawDot(points[i].X, points[i].Y, near[i] ? 2 : 1);

    screen.Render();
    Thread.Sleep(30);
    t += 0.015;
}

Console.ReadKey(intercept: true);
Console.CursorVisible = true;