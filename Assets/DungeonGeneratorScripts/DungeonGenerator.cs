using System;
using System.Xml.Serialization;
using Assets.DungeonGeneratorScripts;
using UnityEngine;

public class DungeonGenerator: MonoBehaviour
{
    public DungeonSettings configuration;

    private void Start()
    {
        if (Checksettings())
        {
            CreateDungeon();
        }
    }

    private bool Checksettings()
    {
        if (configuration.minIterations <= 0 ||
        configuration.maxIterations <= 0 ||
        configuration.offset <= 0 ||
        configuration.minRoomWidth <= 0 ||
        configuration.minRoomLength <= 0 ||
        configuration.minExtensionWidth <= 0 ||
        configuration.maxExtensionWidth <= 0 ||
        configuration.minExtensionLength <= 0 ||
        configuration.maxExtensionLength <= 0 ||
        configuration.corridorWidth <= 0 ||
        configuration.roomWidth <= 0 ||
        configuration.roomLength <= 0)
        {
            Debug.LogError("No parameter can be negative.", this);
            return false;
        }

        if (configuration.minIterations > configuration.maxIterations)
        {
            Debug.LogError("minIterations can't have higher value than maxIterations.", this);
            return false;
        }

        if (configuration.minExtensionWidth > configuration.maxExtensionWidth)
        {
            Debug.LogError("minExtensionWidth can't have higher value than maxExtensionWidth.", this);
            return false;
        }

        if (configuration.minExtensionLength > configuration.maxExtensionLength)
        {
            Debug.LogError("minExtensionLength can't have higher value than maxExtensionLength.", this);
            return false;
        }

        if (configuration.roomWidth <= 0 || configuration.roomLength <= 0)
        {
            Debug.LogError("Plane sizes (roomWidth and roomLength) have to have a value above 0.", this);
            return false;
        }

        if (configuration.minRoomWidth <= 0 || configuration.minRoomLength <= 0)
        {
            Debug.LogError("Minimal room sizes (minRoomWidth and minRoomLength) have to have a value above 0.", this);
            return false;
        }

        int minOffsetRequirement = configuration.offset * 3;
        if (configuration.minRoomWidth < minOffsetRequirement || configuration.minRoomLength < minOffsetRequirement)
        {
            Debug.LogError("Minimal room sizes (minRoomWidth and minRoomLength) have to be at least 3 times bigger than the offset.", this);
            return false;
        }

        if (configuration.roomWidth < configuration.minRoomWidth || configuration.roomLength < configuration.minRoomLength)
        {
            Debug.LogError("Plane sizes (roomWidth, roomLength) can't be less than the values of minimal room sizes.", this);
            return false;
        }

        int minRoomSide = Math.Min(configuration.minRoomWidth, configuration.minRoomLength);
        if (configuration.corridorWidth >= minRoomSide)
        {
            Debug.LogError("corridorWidth must be less than minimal room size", this);
            return false;
        }

        return true;
    }

    private void CreateDungeon()
    {
        //creating the area for each room with BinarySpacePartitioning (it slices the parent room in half always)
        BinarySpacePartitioning partitioner = new BinarySpacePartitioning(configuration);
        partitioner.RunBSP();

        //create the rooms with some extension to diversify the shapes of the rooms
        RoomAreaGenerator roomAreaGenerator = new RoomAreaGenerator(configuration, partitioner.Rooms);

        // 
    }
}
