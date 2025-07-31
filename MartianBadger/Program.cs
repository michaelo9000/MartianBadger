using System.Text;
using MartianBadger;

Console.WriteLine("Welcome, Captain FUNNYNAME.");
Console.WriteLine("Your legion of robots is standing by.");

// TODO read from file
var input = @"5 3
1 1 E
RFRFRFRF
3 2 N
FRRFLLFFRRFLL
0 3 W
LLFFFLFLFL
";

var inputLines = input.Split('\n');

Console.WriteLine("I've read your inputs as:");

foreach (var line in inputLines)
{
    Console.WriteLine(line);
}

var robots = InputParser.GetRobots(input);

foreach (var robot in robots)
{
    foreach (var instruction in robot.Instructions)
    {
        robot.ReceiveInstruction(instruction);
    }
}