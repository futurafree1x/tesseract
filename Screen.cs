using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

/// <summary>
/// grid of characters to draw into, then send to the console in one write
/// draw to memory first and writing a whole frame at once will avoid flicker
/// </summary>

class Screen
{
    public int Width { get; }
    public int Height { get; }
    private readonly char[,] buffer;

    public Screen(int width, int height)
    {
        Width = width;
        Height = height;
        buffer = new char[height, width];
        Clear();
    }

    public void Clear()
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                buffer[y, x] = ' ';
            }
        }
    }

    public void Plot(int x, int y, char c)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height)
        {
            return;
        }
        buffer[y, x] = c;
    }
    /// <summary>
    /// Bresenham's line algorithm
    /// </summary>
    
    public void DrawLine(int x0, int y0, int x1, int y1, char c)
    {
        int dx = Math.Abs(x1 - x0), sx = x0 < x1 ? 1 : -1;
        int dy = -Math.Abs(y1 - y0), sy = y0 < y1 ? 1 : -1;
        int err = dx + dy;

        while (true)
        {
            Plot(x0, y0, c);
            if (x0 == x1 && y0 == y1) break;
            int e2 = 2 * err;
            if (e2 >= dy) { err += dy; x0 += sx; }
            if (e2 <= dx) { err += dx; y0 += sy; }
        }
    }

    public void Render()
    {
        var sb = new StringBuilder(Width * Height + Height);
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                sb.Append(buffer[y, x]);
            }
            sb.Append('\n');
        }
        Console.SetCursorPosition(0, 0);
        Console.Write(sb.ToString());
    }
}

