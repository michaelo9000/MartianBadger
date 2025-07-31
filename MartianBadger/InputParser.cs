using System.Text.RegularExpressions;

namespace MartianBadger
{
    public static class InputParser
    {
        public static (Position, List<Robot>) GetRobots(string input)
        {
            var lines = input.Split(
                new string[] { "\r\n", "\r", "\n" },
                StringSplitOptions.None
            );

            var gridMax = lines[0].Split(" ");
            // Foregoing input validation because I trust you...
            var gridMaxPos = new Position(int.Parse(gridMax[0]), int.Parse(gridMax[1]));

            var robots = new List<Robot>();

            // Start at index 1, because the first line is the grid boundary.
            for (int i = 1; i < lines.Length; i++)
            {
                var thisLine = lines[i];
                if (string.IsNullOrWhiteSpace(thisLine))
                    continue;

                i++;
                var instructionLine = lines[i];

                var lineData = thisLine.Split(" ");
                var robot = new Robot(int.Parse(lineData[0]), int.Parse(lineData[1]), lineData[2], instructionLine);
                robots.Add(robot);
            }

            return (gridMaxPos, robots);
        }
    }
}
