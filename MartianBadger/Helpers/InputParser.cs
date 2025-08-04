namespace MartianBadger
{
    public static class InputParser
    {
        /// <summary>
        /// Processes input data in the format:
        /// X Y (grid maximum)
        /// X Y O (robot position and orientation)
        /// FRL (instruction sequence)
        /// Returns a <see cref="Position"/> containing the grid maximum and a <see cref="Robot"/> List - one Robot for each pair of Robot datums in the input string.
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static (Position, List<Robot>) Parse(string input)
        {
            var lines = input.Split(
                new string[] { "\r\n", "\r", "\n" },
                StringSplitOptions.None
            );

            var gridMax = lines[0].Split(" ");
            // I have prioritised testing the robot instruction logic over adding validation, exception handling, and tests for the input parsing
            // because I assume the user of this app will be familiar with the required data format.
            var gridMaxPos = new Position(int.Parse(gridMax[0]), int.Parse(gridMax[1]));

            var robots = new List<Robot>();

            // Start at index 1, because the first line is the grid boundary.
            // Note that the body of the loop skips forward halfway in order to process each pair of two lines together.
            for (int i = 1; i < lines.Length; i++)
            {
                var thisLine = lines[i];
                // Allow for empty lines between data pairs.
                if (string.IsNullOrWhiteSpace(thisLine))
                    continue;

                // Skip to the instruction line.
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
