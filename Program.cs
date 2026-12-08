Console.CursorVisible = false;
var screen = new Screen(80, 24);

int frame = 0;

while (!Console.KeyAvailable)
{
    screen.Clear();

    for (int x = 0; x < screen.Width; x++)
    {
        screen.Plot(x, 0, '#');
        screen.Plot(x, screen.Height - 1, '#');
    }
    for (int y = 0; y < screen.Height; y++)
    {
        screen.Plot(0, y, '#');
        screen.Plot(screen.Width - 1, y, '#');
    }

    screen.Plot(1 + frame % (screen.Width - 2), screen.Height / 2, '@');

    screen.Render();
    Thread.Sleep(30);
    frame++;

}

Console.CursorVisible = true;