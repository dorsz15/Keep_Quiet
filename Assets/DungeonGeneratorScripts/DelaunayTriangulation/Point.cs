using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.DungeonGeneratorScripts
{
    internal class Point
    {
        public Vector2Int Vector { get; set; }

        public Point(Vector2Int vector) => this.Vector = vector;
    }
}
