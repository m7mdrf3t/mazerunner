
using System;

public class player
{
    public char playesymbol { get; set; } = '@';
    public int x { get; set; } = 1;
    public int y { get; set; } = 1;
    public int health { get; set; } = 100;
    public player(int StartX, int StartY)
    {
        StartX = x;
        StartY = y;
    }
}