

public class Renderer
{
    public void draw(Map map, player player)
    {
        Console.Clear();

        for (int y = 0; y < map.height; y++)
        {
            for (int x = 0; x < map.width; x++)
            {
                if (player.x == x && player.y == y)
                {
                    Console.Write(player.playesymbol);
                }
                else
                {
                    Console.Write(map.GetCharAt(x, y));
                }
            }
            Console.WriteLine();
        }
    }
    
    public void writeWinMessage()
    {
        Console.Clear();
        Console.WriteLine("Congratulations! You've reached the goal!");
    }
    
}