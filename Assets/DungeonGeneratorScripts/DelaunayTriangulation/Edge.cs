using System;

namespace Assets.DungeonGeneratorScripts
{
    internal class Edge
    {
        //just references
        public Point pointOne { get; }
        public Point pointTwo { get; }

        public Edge(Point pointOne, Point pointTwo)
        {
            this.pointOne = pointOne;
            this.pointTwo = pointTwo;
        }

        //for hashsets to determine which are unique
        public bool Equals(Edge other)
        {
            if (other is null) return false;
            return (pointOne.Equals(other.pointOne) && pointTwo.Equals(other.pointTwo))||
                    (pointOne.Equals(other.pointTwo) && pointTwo.Equals(other.pointOne));
        }

        public override bool Equals(object obj) => Equals(obj as Edge);

        public override int GetHashCode() => HashCode.Combine(pointOne, pointTwo);
    }
}
