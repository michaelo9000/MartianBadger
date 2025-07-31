using MartianBadger;
using FluentAssertions;

namespace Tests
{
    public class RobotTests
    {
        [Fact]
        public void RotateRight_FromNorth()
        {
            var robot = new Robot(0, 0, "N", "");
            robot.Rotate(1);
            robot.Orientation.Should().Be(Orientation.E);
        }
        
        [Fact]
        public void RotateRight_FromEast()
        {
            var robot = new Robot(0, 0, "E", "");
            robot.Rotate(1);
            robot.Orientation.Should().Be(Orientation.S);
        }
        
        [Fact]
        public void RotateRight_FromSouth()
        {
            var robot = new Robot(0, 0, "S", "");
            robot.Rotate(1);
            robot.Orientation.Should().Be(Orientation.W);
        }
        
        [Fact]
        public void RotateRight_FromWest()
        {
            var robot = new Robot(0, 0, "W", "");
            robot.Rotate(1);
            robot.Orientation.Should().Be(Orientation.N);
        }
        
        [Fact]
        public void RotateLeft_FromNorth()
        {
            var robot = new Robot(0, 0, "N", "");
            robot.Rotate(-1);
            robot.Orientation.Should().Be(Orientation.W);
        }
        
        [Fact]
        public void RotateLeft_FromEast()
        {
            var robot = new Robot(0, 0, "E", "");
            robot.Rotate(-1);
            robot.Orientation.Should().Be(Orientation.N);
        }
        
        [Fact]
        public void RotateLeft_FromSouth()
        {
            var robot = new Robot(0, 0, "S", "");
            robot.Rotate(-1);
            robot.Orientation.Should().Be(Orientation.E);
        }

        [Fact]
        public void RotateLeft_FromWest()
        {
            var robot = new Robot(0, 0, "W", "");
            robot.Rotate(-1);
            robot.Orientation.Should().Be(Orientation.S);
        }

        [Theory]
        [InlineData(-1, 0)]
        [InlineData(0, -1)]
        [InlineData(6, 0)]
        [InlineData(0, 6)]
        public void IsLost(int robotX, int robotY)
        {
            var gridMax = new Position(5, 5);
            var robot = new Robot(robotX, robotY, "N", "");
            robot.CheckIfLost(gridMax);
            robot.IsLost.Should().BeTrue();
        }

        [Theory]
        [InlineData(0, 0)]
        [InlineData(5, 0)]
        [InlineData(0, 5)]
        public void NotLost(int robotX, int robotY)
        {
            var gridMax = new Position(5, 5);
            var robot = new Robot(robotX, robotY, "N", "");
            robot.CheckIfLost(gridMax);
            robot.IsLost.Should().BeFalse();
        }
    }
}