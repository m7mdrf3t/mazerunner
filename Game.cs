
using System;

public class Game
{

    public readonly Renderer renderer;
    public readonly Map map;
    public readonly player player;
    public bool _isGameOver = false;

    public Game(string mapPath)
    {
        map = new Map(mapPath);
        var startPosition = map.FindPlayerStartingPoint();
        if (startPosition == null)
        {
            throw new Exception("No starting point found on the map.");
        }
        player = new player(startPosition.Value.Item1, startPosition.Value.Item2);
        renderer = new Renderer();
    }

    public void Run()
    {
        while (!_isGameOver)
        {
            renderer.draw(map, player);
            handleInput();
            checkWinCondition();
        }        

        renderer.draw(map, player);
        renderer.writeWinMessage();

    }

    public void handleInput()
    {
        ConsoleKeyInfo keyInfo = Console.ReadKey(true);
        ConsoleKey key = keyInfo.Key;

        int newX = player.x;
        int newY = player.y;

        switch (key)
        {
            case ConsoleKey.W:
            case ConsoleKey.UpArrow:
                newY--;
                break;
            case ConsoleKey.S:
            case ConsoleKey.DownArrow:
                newY++;
                break;
            case ConsoleKey.A:
            case ConsoleKey.LeftArrow:
                newX--;
                break;
            case ConsoleKey.D:
            case ConsoleKey.RightArrow:
                newX++;
                break;
            case ConsoleKey.Escape:
                _isGameOver = true;
                return;
        }

        if (map.IsWalkable(newX, newY))
        {
            player.x = newX;
            player.y = newY;
        }

    }
    
    public void checkWinCondition()
    {
        Console.WriteLine(map.GetCharAt(player.x,player.y));    
        if(map.GetCharAt(player.x,player.y) == map.goalSymbol)
        {
            _isGameOver = true;
            renderer.writeWinMessage();
        }
    }







}