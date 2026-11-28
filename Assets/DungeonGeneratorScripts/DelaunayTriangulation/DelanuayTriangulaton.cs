using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

namespace Assets.DungeonGeneratorScripts
{
    /// <summary>
    /// The algo is Bowyer-Watson (NOT OPTIMIZED :DDD)
    /// 1.We create a Super Triangle that contains all the DataPoints (Center Points of our rooms in our case)
    /// 2. We choose random DataPoint.
    /// 3. We check all the triangles if their circumcircle contains the chosen DataPoint so >= 0 
    /// 4. We select all the triangles that check this condition (bad triangles)
    /// 5. We delete edges that are a part of more than one bad triangle
    /// 6. We connect the points from the 'border' edges of the bad triangles with the DataPoint
    /// 7. Repeat
    /// 8. After finishing we delete the edges and points we added to create the super Triangle
    /// https://www.youtube.com/shorts/8pD-G437f84
    /// </summary>
    internal class DelanuayTriangulaton
    {
        private DungeonSettings _settings { get; }
        private List<Room> _rooms { get; }
        private int GridSize { get; set; }

        public List<Edge> Edges { get; set; }
        public List<Triangle> Triangles { get; set; }
        public List<Point> Points { get; set; }

        public DelanuayTriangulaton(List<Room> rooms, DungeonSettings settings)
        {
            _settings = settings;
            _rooms = rooms;
        }

        internal void CreateGraph()
        {
            //initialize
            SetGrid();
            SetPoints();

            //set super triangle
            CreateTrinagle(Points[Points.Count - 3], Points[Points.Count - 2], Points[Points.Count - 1]);

            //the loop :D
            foreach (Point point in Points.Take(Points.Count - 3))
            {
                List<Triangle> badTriangles = new List<Triangle>();
                List<Edge> badEdges = new List<Edge>();

                foreach(Triangle triangle in Triangles)
                {
                    //we mark 'bad triangles'
                    if (CheckCircumcircle(triangle))
                    {
                        badTriangles.Add(triangle);
                        badEdges.Add(triangle.EdgeOne);
                        badEdges.Add(triangle.EdgeTwo);
                        badEdges.Add(triangle.EdgeThree);
                    }

                    //if we have bad triangles than we delete these + delete double edges
                    if(badTriangles.Count > 0)
                    {
                        foreach(Triangle badTriangle in badTriangles)
                        {
                            Triangles.Remove(badTriangle);
                        }
                        
                        foreach(Edge edge in badEdges)
                        {
                            Edges.Remove(edge);
                        }

                        var counts = badEdges.GroupBy(x => x).ToDictionary(g => g.Key, g => g.Count());
                        Stack<Edge> duplicates = new Stack<Edge>(badEdges.Where(x => counts[x] > 1).Reverse());

                        foreach(Edge edge in duplicates)
                        {
                            badEdges.Remove(edge);
                        }


                        //we create new Triangles and egdes leading to the new DataPoint
                        foreach(Edge edge in badEdges)
                        {
                            CreateTrinagle(edge.pointOne, edge.pointTwo, point);
                        }
                    }
                }
            }

            //cleanup super triangle
            var lastThreePoints = Points.TakeLast(3).ToHashSet();

            Triangles.RemoveAll(t => lastThreePoints.Contains(t.pointOne) || lastThreePoints.Contains(t.pointTwo) || lastThreePoints.Contains(t.pointThree));
            Edges.RemoveAll(e => lastThreePoints.Contains(e.pointOne) || lastThreePoints.Contains(e.pointTwo));
        }

        private bool CheckCircumcircle(Triangle triangle)
        {
            Point a = triangle.pointOne;
            Point b = triangle.pointTwo;
            Point c = triangle.pointThree;

            //check if points are counter clockwise, if not swap point b and c
            if (Orientation(a, b, c) < 0)
            {
                Point temp = b;
                b = c; c = temp;
            }

            int det = (a.Vector.x * a.Vector.x + a.Vector.y * a.Vector.y) * (b.Vector.x * c.Vector.y - c.Vector.x * b.Vector.y)
            - (b.Vector.x * b.Vector.x + b.Vector.y * b.Vector.y) * (a.Vector.x * c.Vector.y - c.Vector.x * a.Vector.y)
            + (c.Vector.x * c.Vector.x + c.Vector.y * c.Vector.y) * (a.Vector.x * b.Vector.y - b.Vector.x * a.Vector.y);

            return det >= 0;
        }

        private int Orientation(Point p1, Point p2, Point p3)
        {
            //(b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);
            return (p2.Vector.x - p1.Vector.x) * (p3.Vector.y - p1.Vector.y) - (p2.Vector.y - p1.Vector.y) * (p3.Vector.x - p1.Vector.x);
        }

        private void CreateTrinagle(Point p1, Point p2, Point p3)
        {
            Edge edgeOne = new Edge(p1, p2);
            Edge edgeTwo = new Edge(p1, p3);
            Edge edgeThree = new Edge(p2, p3);

            Triangles.Add(new Triangle(p1, p2, p3, edgeOne, edgeTwo, edgeThree));
            Edges.AddRange(new[]
            {
                edgeOne,edgeTwo, edgeThree
            });
        }
        private void SetGrid()
        {
            GridSize = _settings.roomLength < _settings.roomWidth ? _settings.roomWidth : _settings.roomWidth;
        }
        private void SetPoints()
        {
            foreach (Room room in _rooms)
            {
                Points.Add(new Point(room.Center));
            }
            //additional points for the super triangle
            Points.AddRange(new[]
            {
                new Point(new Vector2Int(0,0)),
                new Point(new Vector2Int(0,GridSize)),
                new Point(new Vector2Int(GridSize,0))
            });
        }
    }
}
