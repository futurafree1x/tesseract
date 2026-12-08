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

