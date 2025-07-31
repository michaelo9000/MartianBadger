using MartianBadger;
using FluentAssertions;

namespace Tests
{
    public class PositionTests
    {
        [Fact]
        public void PositionAddUp()
        {
            var position = new Position(0, 0);
            position.Add(Directions.Up);
            position.X.Should().Be(0);
            position.Y.Should().Be(1);
        }

        [Fact]
        public void PositionAddRight()
        {
            var position = new Position(0, 0);
            position.Add(Directions.Right);
            position.X.Should().Be(1);
            position.Y.Should().Be(0);
        }

        [Fact]
        public void PositionAddDown()
        {
            var position = new Position(0, 0);
            position.Add(Directions.Down);
            position.X.Should().Be(0);
            position.Y.Should().Be(-1);
        }

        [Fact]
        public void PositionAddLeft()
        {
            var position = new Position(0, 0);
            position.Add(Directions.Left);
            position.X.Should().Be(-1);
            position.Y.Should().Be(0);
        }
    }
}