using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets.DungeonGeneratorScripts
{
    /// <summary>
    /// Not really Delanuay Triangulation but it works
    /// for this case
    /// 
    /// we get to the leaf and then if it has a sibling
    /// we connect them
    /// if the parent's sibling has no children we also create a connection
    /// if the parent's sibling has children the we create a connection only to the
    /// </summary>
    internal class DelanuayTriangulation
    {
    }
}
