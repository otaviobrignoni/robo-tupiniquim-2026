namespace RoboTupiniquim.ConsoleApp;

internal static class Program
{
    private static void Main(string[] args)
    {
        while (true)
        {
            Console.Clear();
            string[] position = Robot.GetValidPosition();
            string commandSequence = Robot.GetValidCommandSequence();
            Robot robot = new();
            robot.SetPosition(position);
            robot.ExecuteCommandSequence(commandSequence);
            robot.WriteCurrentPosition();
            if (!Continue()) break;
        }
    }
    public static bool Continue()
    {
        Console.Write("\nPressione ↵ para continuar ou ESC para sair…");
        while (true)
        {
            ConsoleKey key = Console.ReadKey(true).Key;
            switch (key)
            {
                case ConsoleKey.Enter: return true;
                case ConsoleKey.Escape: return false;
                default: break;
            }
        }
    }
}
