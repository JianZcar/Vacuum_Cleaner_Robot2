using Xunit;

namespace RobotCleaner.Tests
{
    public class BasicTests
    {
        [Fact]
        public void Map_ShouldAddAndDetectDirt()
        {
            var map = new Map(5, 5);
            map.AddDirt(2, 2);

            Assert.True(map.IsDirt(2, 2));
        }

        [Fact]
        public void Robot_ShouldNotMoveIntoObstacle()
        {
            var map = new Map(5, 5);
            var strategy = new PerimeterHuggerStrategy();
            var robot = new Robot(map, strategy);

            map.AddObstacle(1, 0);
            bool result = robot.Move(1, 0);

            Assert.False(result);
            Assert.Equal(0, robot.X);
            Assert.Equal(0, robot.Y);
        }
    }
}
