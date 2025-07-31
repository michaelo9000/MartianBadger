using MartianBadger;
using FluentAssertions;

namespace Tests
{
    public class RobotControllerTests
    {
        [Fact]
        public void SampleDataRun()
        {
            var gridMax = new Position(5, 3);

            var robots = new List<Robot>()
            {
                new Robot(1,1,"E", "RFRFRFRF"),
                new Robot(3,2,"N", "FRRFLLFFRRFLL"),
                new Robot(0,3,"W", "LLFFFLFLFL"),
            };

            RobotController.ProcessRobots(robots, gridMax);

            var robotOne = robots[0];
            robotOne.Position.X.Should().Be(1);
            robotOne.Position.Y.Should().Be(1);
            robotOne.Orientation.Should().Be(Orientation.E);
            robotOne.IsLost.Should().BeFalse();

            var robotTwo = robots[1];
            robotTwo.Position.X.Should().Be(3);
            robotTwo.Position.Y.Should().Be(3);
            robotTwo.Orientation.Should().Be(Orientation.N);
            robotTwo.IsLost.Should().BeTrue();

            var robotThree = robots[2];
            robotThree.Position.X.Should().Be(2);
            robotThree.Position.Y.Should().Be(3);
            robotThree.Orientation.Should().Be(Orientation.S);
            robotThree.IsLost.Should().BeFalse();
        }
    }
}