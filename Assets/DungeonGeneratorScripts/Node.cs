using System.Collections.Generic;

namespace Assets.DungeonGeneratorScripts
{
    internal abstract class Node
    {
        public Node Parent { get; set; }
        public List<Node> Children {get;} = new List<Node>();
    }
}
