using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets.DungeonGeneratorScripts
{
    internal class Triangle
    {
        //just reference
        public Point pointOne { get; }
        public Point pointTwo { get; }
        public Point pointThree { get; }

        public Edge EdgeOne { get; }
        public Edge EdgeTwo { get; }
        public Edge EdgeThree { get; }

        public Triangle(Point pointOne, Point pointTwo, Point pointthree, Edge edgeOne, Edge edgeTwo, Edge edgeThree)
        {
            this.pointOne = pointOne;
            this.pointTwo = pointTwo;
            this.pointThree = pointthree;

            this.EdgeOne = edgeOne;
            this.EdgeTwo = edgeTwo;
            this.EdgeThree = edgeThree;
        }

        //for hashsets to determine which are unique
        public bool Equals(Triangle other)
        {
            if (other is null) return false;
            return (pointOne.Equals(other.pointOne) && pointTwo.Equals(other.pointTwo) && pointThree.Equals(other.pointThree)) ||
                (pointOne.Equals(other.pointOne) && pointTwo.Equals(other.pointThree) && pointThree.Equals(other.pointTwo)) ||
                (pointOne.Equals(other.pointTwo) && pointTwo.Equals(other.pointOne) && pointThree.Equals(other.pointThree)) ||
                (pointOne.Equals(other.pointTwo) && pointTwo.Equals(other.pointThree) && pointThree.Equals(other.pointOne)) ||
                (pointOne.Equals(other.pointThree) && pointTwo.Equals(other.pointTwo) && pointThree.Equals(other.pointOne)) ||
                (pointOne.Equals(other.pointThree) && pointTwo.Equals(other.pointOne) && pointThree.Equals(other.pointTwo));
        }

        public override bool Equals(object obj) => Equals(obj as Triangle);

        public override int GetHashCode() => HashCode.Combine(pointOne, pointTwo, pointThree);
    }
}
