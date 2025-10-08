string[] levels = { "map/Level1.txt", "map/Level2.txt" };

for (int i = 0; i < levels.Length; i++)
{
    Console.Clear();
    Console.WriteLine($"Starting Level {i + 1}");
    System.Threading.Thread.Sleep(1000);
    
    try
    {
        Game game = new Game(levels[i]);
        game.Run();
        if(i<levels.Length -1)
        {
            Console.Clear();
            Console.WriteLine($"Level {i + 1} Complete! Press any key to continue to the next level...");
            Console.ReadKey(true);
        }
        else
        {
            Console.Clear();
            Console.WriteLine("Congratulations! You've completed all levels!");
            break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
        break;
    }
    
}

Console.Clear();
Console.WriteLine("Thanks for playing! Press any key to exit.");
