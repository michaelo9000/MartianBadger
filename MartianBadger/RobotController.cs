using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MartianBadger
{
    public static class RobotController
    {
        public static void ProcessRobots(List<Robot> robots, Position gridTopRight)
        {
            foreach (var robot in robots)
            {
                foreach (var instruction in robot.Instructions)
                {
                    // If the previous instruction caused the robot to become lost,
                    // abort the remainder of the instructions.
                    if (robot.IsLost)
                        break;

                    // Instructions always come in the form L (left), R (right) or F (forward).
                    // Expand this method if new instruction types are added.
                    switch (instruction)
                    {
                        case 'L':
                            robot.Rotate(-1);
                            break;
                        case 'R':
                            robot.Rotate(1);
                            break;
                        case 'F':
                            // If there are any lost robots whose position and orientation match those of this robot,
                            // skip over the instruction to move forward.
                            if (!robots.Any(i => i.IsLost && i.Position.X == robot.Position.X && i.Position.Y == robot.Position.Y && i.Orientation == robot.Orientation))
                            {
                                var posBeforeMove = new Position(robot.Position.X, robot.Position.Y);
                                robot.MoveForward();
                                robot.CheckIfLost(gridTopRight);
                                if (robot.IsLost)
                                    robot.Position = posBeforeMove;
                            }
                            break;
                        default:
                            throw new Exception($"The instruction '{instruction}' is unhandled.");
                    }
                }
            }
        }
    }
}
