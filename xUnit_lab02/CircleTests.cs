using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using stp02_c__1;

namespace xUnit_lab02
{
    public class CircleTests
    {
        [Fact]
        public void Radius_RejectsNegative()
        {
            var circle = new Circle();
            circle.Init(0, 0, 5.0);

            circle.Radius = -3.0;

            Assert.Equal(5.0, circle.Radius);
        }

        [Fact]
        public void Radius_AcceptsPositive()
        {
            var circle = new Circle();
            circle.Init(0, 0, 1.0);

            circle.Radius = 10.0;

            Assert.Equal(10.0, circle.Radius);
        }

        [Fact]
        public void Init_CorrectValues()
        {
            var circle = new Circle();
            circle.Init(3.5, -2.0, 4.25);

            var expectedDistance = Math.Sqrt(3.5 * 3.5 + (-2.0) * (-2.0));
            Assert.Equal(expectedDistance, circle.DistanceToOrigin());
            Assert.Equal(4.25, circle.Radius);
        }

        [Theory]
        [InlineData(0, 0, 0)]
        [InlineData(3, 4, 5)]
        [InlineData(-1, -1, 1.4142)]
        public void DistanceToOrigin_Valid(double x, double y, double expected)
        {
            var circle = new Circle();
            circle.Init(x, y, 1.0);

            double distance = circle.DistanceToOrigin();

            Assert.Equal(expected, distance, 6);
        }

        [Fact]
        public void Add_OriginCircles()
        {
            var c1 = new Circle();
            c1.Init(0, 0, 5);
            var c2 = new Circle();
            c2.Init(0, 0, 3);

            var result = Circle.Add(c1, c2);

            Assert.Equal(0, result.DistanceToOrigin());
            Assert.Equal(5 + 3, result.Radius);
        }

        [Fact]
        public void Add_TwoCircles()
        {
            var c1 = new Circle();
            c1.Init(0, 0, 1);
            var c2 = new Circle();
            c2.Init(6, 8, 1);

            var result = Circle.Add(c1, c2);

            double expectedRadius = 1 + 10;
            double expectedX = (0 + 10) / 2.0;

            Assert.Equal(expectedRadius, result.Radius);
            Assert.Equal(expectedX, result.DistanceToOrigin() * Math.Sqrt(2) / 2, 6);
        }

        [Fact]
        public void Display_Succeeds()
        {
            var circle = new Circle();
            circle.Init(1, 2, 3);

            var exception = Record.Exception(() => circle.Display());
            Assert.Null(exception);
        }

        [Fact]
        public void Radius_DefaultZero()
        {
            var circle = new Circle();

            Assert.Equal(0.0, circle.Radius);
        }

        [Theory]
        [InlineData(5, 12, 13)]
        [InlineData(0, 15, 15)]
        public void DistanceToOrigin_Examples(double x, double y, double expected)
        {
            var circle = new Circle();
            circle.Init(x, y, 1);

            Assert.Equal(expected, circle.DistanceToOrigin());
        }

        [Fact]
        public void Add_DoubleSameCircle()
        {
            var c = new Circle();
            c.Init(0, 3, 4);

            var result = Circle.Add(c, c);

            Assert.Equal(6.0, result.Radius);
            Assert.Equal(3.0, result.DistanceToOrigin());
        }
    }
}