using ToyRobot;

namespace ToyRobot.Tests;

public class ToyRobotTests
{
    [Fact]
    public void Place_CorrectPositionAndDirection_ShouldPass()
    {
        var robot = new Robot();

        robot.Place(3, 4, "NORTH");

        Assert.Equal(3, robot.CurX);
        Assert.Equal(4, robot.CurY);
        Assert.Equal("NORTH", robot.directions[robot.CurrentDirectionIndex]);
    }

    [Fact]
    public void Place_InvalidPosition_ShouldFail()
    {
        var robot = new Robot();

        var sw = new StringWriter();
        Console.SetOut(sw);

        robot.Place(5, 5, "NORTH");

        Assert.Contains("Invalid coordinate, please make sure x,y are both between 0 and 4", sw.ToString());
    }

    [Fact]
    public void Place_InvalidDirection_ShouldFail()
    {
        var robot = new Robot();

        var sw = new StringWriter();
        Console.SetOut(sw);

        robot.Place(3, 3, "LEFT");

        Assert.Contains("Invalid direction, please put in one of: NORTH, WEST, SOUTH, EAST", sw.ToString());
    }

    [Fact]
    public void Place_IncorrectParam_ShouldFail()
    {
        var robot = new Robot();

        var sr = new StringReader("PLACE 1,1\nEXIT\n");
        Console.SetIn(sr);

        var sw = new StringWriter();
        Console.SetOut(sw);

        robot.Start();

        Assert.Contains("Invalid PLACE parameters, correct format: PLACE INT,INT,STRING", sw.ToString());

    }

    [Fact]
    public void Move_NotFalling_ShouldPass()
    {
        var robot = new Robot();

        robot.Place(1, 2, "NORTH");
        robot.Move();

        Assert.Equal(1, robot.CurX);
        Assert.Equal(3, robot.CurY);
        Assert.Equal("NORTH", robot.directions[robot.CurrentDirectionIndex]);
    }

    [Fact]
    public void Move_Falling_ShouldFail()
    {
        var robot = new Robot();

        var sw = new StringWriter();
        Console.SetOut(sw);

        robot.Place(1, 4, "NORTH");
        robot.Move();

        Assert.Contains("Robot falling down the table! current command ignored", sw.ToString());
    }

    [Fact]
    public void Left_EastToNorth_ShouldPass()
    {
        var robot = new Robot();

        robot.Place(1, 2, "EAST");
        robot.Left();

        Assert.Equal(0, robot.CurrentDirectionIndex);
    }

    [Fact]
    public void Right_NorthToEast_ShouldPass()
    {
        var robot = new Robot();

        robot.Place(1, 2, "NORTH");
        robot.Right();

        Assert.Equal(3, robot.CurrentDirectionIndex);
    }

    [Fact]
    public void Report_ReportCurrentPosition_ShouldPass()
    {
        var robot = new Robot();

        robot.Place(1, 2, "NORTH");
        robot.Move();

        var sw = new StringWriter();
        Console.SetOut(sw);


        robot.Report();

        Assert.Contains("1, 3, NORTH", sw.ToString());
    }


    // when a robot is not placed on the table, all commands other than place should be ignored
    [Fact]
    public void Move_NotOnTable_ShouldFail()
    {
        var robot = new Robot();

        var sw = new StringWriter();
        Console.SetOut(sw);

        var sr = new StringReader("MOVE\nEXIT\n");
        Console.SetIn(sr);

        robot.Start();

        Assert.Contains("Robot not placed on table yet, please execute PLACE command first", sw.ToString());
    }

    // test cases provided in the email
    [Fact]
    public void Complex_PlaceMoveReport_ShouldPass()
    {
        var robot = new Robot();

        robot.Place(0, 0, "NORTH");
        robot.Move();
        robot.Report();

        Assert.Equal(0, robot.CurX);
        Assert.Equal(1, robot.CurY);
        Assert.Equal("NORTH", robot.directions[robot.CurrentDirectionIndex]);
    }

    [Fact]
    public void Complex_PlaceRotateReport_ShouldPass()
    {
        var robot = new Robot();

        robot.Place(0, 0, "NORTH");
        robot.Left();
        robot.Report();

        Assert.Equal(0, robot.CurX);
        Assert.Equal(0, robot.CurY);
        Assert.Equal("WEST", robot.directions[robot.CurrentDirectionIndex]);
    }

    [Fact]
    public void Complex_PlaceMoveRotateReport_ShouldPass()
    {
        var robot = new Robot();

        robot.Place(1, 2, "EAST");
        robot.Move();
        robot.Move();
        robot.Left();
        robot.Move();
        robot.Report();

        Assert.Equal(3, robot.CurX);
        Assert.Equal(3, robot.CurY);
        Assert.Equal("NORTH", robot.directions[robot.CurrentDirectionIndex]);
    }
}
