using MartianBadger;

Console.WriteLine("Welcome, CAPT. MATTHEW PAIGE DAMON.");
Console.WriteLine("Your legion of robots is standing by.");

Console.WriteLine("Reading your input from input.txt...");

var filePath = Path.Combine(Directory.GetCurrentDirectory(), "input.txt");
var input = File.ReadAllText(filePath);

var (gridMax, robots) = InputParser.Parse(input);

Console.WriteLine("Sending instructions to robots...");
RobotController.ProcessRobots(robots, gridMax);

Console.WriteLine("Robot adventures complete. Here are their current positions:");

foreach (var robot in robots)
{
    Console.WriteLine($"{robot.Position.X} {robot.Position.Y} {robot.Orientation} {(robot.IsLost ? "LOST" : "")}");
}
