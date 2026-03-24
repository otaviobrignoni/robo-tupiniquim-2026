namespace RoboTupiniquim.ConsoleApp;

public class Robot
{
    public Robot()
    {
        Position = new int[2];
    }
    public Robot(int x, int y, char direction)
    {
        Position = [x, y];
        Direction = direction;
    }
    private int[] Position;
    private char Direction;


    public static string GetValidCommandSequence()
    {
        string commandSequence = GetString("Digite a sequência de comandos (DEM)");

        while (!RobotRegex.ValidCommandSequence().IsMatch(commandSequence))
            commandSequence = GetString("Formato inválido, tente novamente (Exemplo: DMEMEMEMM)");

        return commandSequence;
    }
    public void ExecuteCommandSequence(string commandSequence)
    {
        foreach (var command in commandSequence)
        {
            switch (command)
            {
                case 'D': TurnRight(); break;
                case 'E': TurnLeft(); break;
                case 'M': Move(); break;

            }
        }
        void Move()
        {
            switch (Direction)
            {
                case 'N': Position[1]++; break;
                case 'S': Position[1]--; break;
                case 'L': Position[0]++; break;
                case 'O': Position[0]--; break;
            }
        }
        void TurnRight()
        {
            switch (Direction)
            {
                case 'N': Direction = 'L'; break;
                case 'S': Direction = 'O'; break;
                case 'L': Direction = 'S'; break;
                case 'O': Direction = 'N'; break;
            }
        }
        void TurnLeft()
        {
            switch (Direction)
            {
                case 'N': Direction = 'O'; break;
                case 'S': Direction = 'L'; break;
                case 'L': Direction = 'N'; break;
                case 'O': Direction = 'S'; break;
            }
        }
    }
    public static string[] GetValidPosition()
    {
        string position = GetString("Digite a posição inicial (x y NSLO)");

        while (!RobotRegex.ValidPositionFormat().IsMatch(position))
            position = GetString("Formato inválido, tente novamente (Exemplo: 1 2 N)");

        return RobotRegex.CleanPositionFormat().Split(position);
    }
    public void SetPosition(string[] position)
    {
        Position[0] = int.Parse(position[0]);
        Position[1] = int.Parse(position[1]);
        Direction = position[2][0];
    }

    public void WriteCurrentPosition()
    {
        Console.WriteLine($"A posição atual do robo é {Position[0]} {Position[1]} {Direction}");
    }

    private static string GetString(string msg)
    {
        Console.WriteLine(msg);
        Console.Write("> ");
        return Console.ReadLine()?.Trim().ToUpperInvariant() ?? string.Empty;
    }
}
