

using System.Data;

public class Map
{
    public char[,] _Grid { get; set; }
    public int width { get; set; } = 20;
    public int height { get; set; } = 10;
    public char wallSymbol { get; set; } = '#';
    public char floorSymbol { get; set; } = '.';
    public char playerSymbol { get; set; } = '@';
    public char goalSymbol { get; set; } = 'X';


    public Map(string pathName)
    {
        string[] lines = File.ReadAllLines(pathName);
        height = lines.Length;
        width = lines[0].Length;
        _Grid = new char[width, height];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                _Grid[x, y] = lines[y][x];
            }
        }

    }

    public void DrawMap()
    {
        Console.Clear();
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Console.Write(_Grid[x, y]);
            }
            Console.WriteLine();
        }
    }

    public bool IsWalkable(int x, int y)
    {
        if (x < 0 || y < 0 || x >= width || y >= height)
        {
            return false;
        }
        return _Grid[x, y] != wallSymbol;        
    }

    public char GetCharAt(int x, int y)
    {
        if (x < 0 || y < 0 || x >= width || y >= height)
        {
            return ' ';
        }
        return _Grid[x, y];
    }
    
    public (int , int )? FindPlayerStartingPoint()
    {
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (_Grid[x, y] == playerSymbol)
                {
                    _Grid[x, y] = floorSymbol; // Replace player symbol with floor symbol
                    return (x, y);
                }
            }
        }
        return null;
    }
    
}