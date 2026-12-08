Console.CursorVisible = false;
var screen = new Screen(80, 24);

int cx = screen.Width / 2, cy = screen.Height / 2;
const int Spokes = 12;
double t = 0;

while (!Console.KeyAvailable)
{
    screen.Clear();

    for (int i = 0; i < Spokes; i++)
    {
        double angle = t + i * 2 * Math.PI / Spokes;
        int ex = cx + (int)Math.Round(Math.Cos(angle) * 22);   // wider in x - console cells are tall
        int ey = cy + (int)Math.Round(Math.Sin(angle) * 11);
        screen.DrawLine(cx, cy, ex, ey, '.');
    }

    screen.Render();
    Thread.Sleep(30);
    t += 0.02;
}

Console.CursorVisible = true;