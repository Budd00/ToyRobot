// This is a simple toy robot console app, accepting user inputs from the console, valid commands are:
// PLACE X, Y, F --- place the robot at position (x,y), facing F. Where (0,0) indicates the origin (south-west corner), (4,4) indicates the north-east corner 
// MOVE --- move the robot 1 unit towards the current direction facing
// LEFT --- turns the robot 90 degrees to the left
// RIGHT --- turns the robot 90 degrees to the right
// REPORT --- report the robot's current position and facing direction
// PLACE must be executed first for the robot to accept any further command, any MOVE resulting the robot falling down from the table will be ignored
// Author: Xinhao Hao
namespace ToyRobot;

public class Program
{
    public static void Main(string[] args)
    {
        var robot = new Robot();
        robot.Start();
    }
}

public class Robot
    {

    // indicates the directions a robot can face to
    public readonly string[] directions = { "NORTH", "WEST", "SOUTH", "EAST" };

    // expected Commands
    private enum Commands { PLACE, MOVE, LEFT, RIGHT, REPORT }

    // Index of direction the robot is currently facing
    public int CurrentDirectionIndex { get; private set; }

    // indicates if the robot is placed on the table, default to false, if false, the robot can only take place command
    private bool onTable = false;

    // Current position of the robot
    public int CurX { get; private set; }
    public int CurY { get; private set; }

    private string notOnTableWarning = "Robot not placed on table yet, please execute PLACE command first";

    // place the robot at position X,Y, facing F.
    public void Place(int x, int y, string F)
    {
        // invalid x or y, output error message
        if (x >= 5 || x < 0 || y >= 5 || y < 0)
        {
            Console.WriteLine("Invalid coordinate, please make sure x,y are both between 0 and 4");
        }

        else
        {
            CurX = x;
            CurY = y;

            // check if F is a valid direction, otherwise output error message
            int index = Array.IndexOf(directions, F);
            if (index >= 0)
            {
                CurrentDirectionIndex = index;
                Console.WriteLine($"Successfully placed robot at {x}, {y}, facing {F}");
                onTable = true;
            }
            else
            {
                Console.WriteLine("Invalid direction, please put in one of: NORTH, WEST, SOUTH, EAST");
            }

        }

    }

    // Moves the robot 1 unit towards it's current direction, prevents from falling
    public void Move()
    {
        string moveSucessMessage = "Successfully moved";
        if (onTable)
        {
            // prevent the robot from falling
            if (CurY == 4 && CurrentDirectionIndex == 0 ||
                CurY == 0 && CurrentDirectionIndex == 2 ||
                CurX == 4 && CurrentDirectionIndex == 3 ||
                CurX == 0 && CurrentDirectionIndex == 1)
            {
                Console.WriteLine("Robot falling down the table! current command ignored");
            }
            else
            {
                switch (CurrentDirectionIndex)
                {
                    case 0:
                        CurY++;
                        Console.WriteLine(moveSucessMessage);
                        break;
                    case 1:
                        CurX--;
                        Console.WriteLine(moveSucessMessage);
                        break;
                    case 2:
                        CurY--;
                        Console.WriteLine(moveSucessMessage);
                        break;
                    case 3:
                        CurX++;
                        Console.WriteLine(moveSucessMessage);
                        break;
                }
            }
        }
        else
        {
            Console.WriteLine(notOnTableWarning);
        }

    }

    // since we're only turning 90 degrees, the result of a rotation will be the direction next to the current one
    // Turn left
    public void Left()
    {
        if (onTable)
        {
            CurrentDirectionIndex = CurrentDirectionIndex == 3 ? 0 : CurrentDirectionIndex + 1;
            Console.WriteLine("Successfully turned left");
        }
        else
        {
            Console.WriteLine(notOnTableWarning);
        }
    }

    // Turn right
    public void Right()
    {
        if (onTable)
        {
            CurrentDirectionIndex = CurrentDirectionIndex == 0 ? 3 : CurrentDirectionIndex - 1;
            Console.WriteLine("Successfully turned right");
        }
        else
        {
            Console.WriteLine(notOnTableWarning);
        }
    }

    // report the current location and direction
    public void Report()
    {
        if (onTable)
        {
            Console.WriteLine($"{CurX}, {CurY}, {directions[CurrentDirectionIndex]}");
        }
        else
        {
            Console.WriteLine(notOnTableWarning);
        }
    }

    // brings up the console app
    public void Start()
    {
        string welcomeMessage = """
    Welcome, this is a robot simulator, commands you can apply are:
    PLACE X,Y,F
    MOVE
    LEFT
    RIGHT
    REPORT
    """;

        string latestInput = "";

        Console.WriteLine(welcomeMessage);
        while (latestInput.ToUpper() != "EXIT")
        {
            Console.WriteLine("Please input the next command, key-in \"EXIT\" stop:");
            latestInput = Console.ReadLine();
            // ignore whitespace and null
            if (string.IsNullOrWhiteSpace(latestInput)) continue;
            // extract the command
            string command = latestInput?.Trim().Split(' ')[0];
            switch (command)
            {
                case "PLACE":
                    try
                    {
                        // extract the PLACE parameters
                        var param = latestInput?.Trim().Split(' ')[1].Split(',');
                        Place(Convert.ToInt32(param[0]), Convert.ToInt32(param[1]), param[2]);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine("Invalid PLACE parameters, correct format: PLACE INT,INT,STRING");
                    }
                    break;
                case "MOVE":
                    Move();
                    break;
                case "LEFT":
                    Left();
                    break;
                case "RIGHT":
                    Right();
                    break;
                case "REPORT":
                    Report();
                    break;
                default:
                    Console.WriteLine($"Invalid command: {latestInput}, supported commands are:\r\nPLACE X,Y,F\r\nMOVE\r\nLEFT\r\nRIGHT\r\nREPORT");
                    break;
            }
        }
    }

}
