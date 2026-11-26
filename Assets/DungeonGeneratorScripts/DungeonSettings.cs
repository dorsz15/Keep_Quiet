using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

[Serializable]
public class DungeonSettings
{
    [Header("Iterations range")]
    [Tooltip("Max and min depth of a node")]
    public int maxIterations;
    public int minIterations;

    [Header("Offset")]
    public int offset;

    [Header("Room sizes")]
    public int minRoomWidth;
    public int minRoomLength;

    [Header("Room extensions sizes")]
    public int minExtensionWidth;
    public int maxExtensionWidth;
    public int minExtensionLength;
    public int maxExtensionLength;

    [Header("Corridor sizes")]
    public int corridorWidth;

    [Header("Starting plane size")]
    public int roomWidth;
    public int roomLength;
}
