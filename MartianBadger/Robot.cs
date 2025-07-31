namespace MartianBadger
{
    public class Robot
    {
        public Robot(int x, int y, string orientation, string instructions)
        {
            Position = new Position(x, y);
            Orientation = (Orientation)Enum.Parse(typeof(Orientation), orientation);
            Instructions = instructions.ToArray();
        }

        public Position Position { get; set; }
        public Orientation Orientation { get; set; }
        public char[] Instructions { get; set; }
        public bool IsLost { get; set; }

        // Instructions always come in the form L (left), R (right) or F (forward).
        // Expand this method if new instruction types are added.
        public void ReceiveInstruction(char instruction)
        {
            switch (instruction)
            {
                case 'L':
                    Rotate(-1);
                    break;
                case 'R':
                    Rotate(1);
                    break;
                case 'F':
                    MoveForward();
                    break;
                default:
                    throw new Exception($"The instruction '{instruction}' is unhandled.");
            }

            // TODO check if lost.
        }

        internal void Rotate(int direction)
        {
            // Convert the orientation into its index in the enum,
            // and then traverse the ordered enum up or down to rotate clockwise or anticlockwise.
            var newOrientationIndex = (int)Orientation + direction;
            // Since there are only four possible orientations, cycle back around above index 3.
            if (newOrientationIndex > 3)
                newOrientationIndex = 0;
            // If the new orientation is negative, cycle to the top one.
            else if (newOrientationIndex < 0)
                newOrientationIndex = 3;

            Orientation = (Orientation)newOrientationIndex;
        }

        internal void MoveForward()
        {
            // TODO check lost robots.

            switch (Orientation)
            {
                case Orientation.N:
                    Position.Add(Directions.Up);
                    break;
                case Orientation.E:
                    Position.Add(Directions.Right);
                    break;
                case Orientation.S:
                    Position.Add(Directions.Down);
                    break;
                case Orientation.W:
                    Position.Add(Directions.Left);
                    break;
                default:
                    throw new Exception($"The orientation '{Orientation}' is unhandled.");
            }
        }
    }
}
