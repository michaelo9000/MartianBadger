using MartianBadger;

Console.WriteLine("Welcome, Captain FUNNYNAME.");
Console.WriteLine("Your legion of robots is standing by.");

Console.WriteLine("Reading your input...");

var filePath = Path.Combine(Directory.GetCurrentDirectory(), "input.txt");
var input = File.ReadAllText(filePath);

var (gridMax, robots) = InputParser.GetRobots(input);

Console.WriteLine("Sending instructions to robots...");
RobotController.ProcessRobots(robots, gridMax);

Console.WriteLine("Robot adventures complete. Here are their current positions:");

foreach(var robot in robots)
{
    Console.WriteLine($"{robot.Position.X} {robot.Position.Y} {robot.Orientation.ToString()} {(robot.IsLost ? "LOST" : "")}");
}
