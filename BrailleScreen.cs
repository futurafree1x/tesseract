using System.Text;

class BrailleScreen
{
    public int Width { get; }    // in console cells
    public int Height { get; }
    public int PixelWidth => Width * 2;
    public int PixelHeight => Height * 4;

    private readonly byte[,] cells;

    private static readonly int[,] DotBit =
    {
        { 0x01, 0x02, 0x04, 0x40 },   // left column, rows 0-3
        { 0x08, 0x10, 0x20, 0x80 },   // right column, rows 0-3
    };

    public BrailleScreen(int width, int height)
    {
        Width = width;
        Height = height;
        cells = new byte[height, width];
    }

    public void Clear() => Array.Clear(cells);

    public void Plot(int px, int py)
    {
        if (px < 0 || px >= PixelWidth || py < 0 || py >= PixelHeight) return;
        cells[py / 4, px / 2] |= (byte)DotBit[px % 2, py % 4];
    }

    /// <summary>Bresenham's line in pixels </summary>
    public void DrawLine(int x0, int y0, int x1, int y1, int every = 1)
    {
        int dx = Math.Abs(x1 - x0), sx = x0 < x1 ? 1 : -1;
        int dy = -Math.Abs(y1 - y0), sy = y0 < y1 ? 1 : -1;
        int err = dx + dy;

        for (int n = 0; ; n++)
        {
            if (n % every == 0) Plot(x0, y0);
            if (x0 == x1 && y0 == y1) break;
            int e2 = 2 * err;
            if (e2 >= dy) { err += dy; x0 += sx; }
            if (e2 <= dx) { err += dx; y0 += sy; }
        }
    }

    public void DrawDot(int cx, int cy, int radius)
    {
        for (int y = -radius; y <= radius; y++)
            for (int x = -radius; x <= radius; x++)
                if (x * x + y * y <= radius * radius + radius)   
                    Plot(cx + x, cy + y);
    }

    public void Render()
    {
        var sb = new StringBuilder(Width * Height + Height);
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
                sb.Append(cells[y, x] == 0 ? ' ' : (char)(0x2800 + cells[y, x]));   
            if (y < Height - 1) sb.Append('\n');   
        }
        Console.SetCursorPosition(0, 0);
        Console.Write(sb.ToString());
    }
}
