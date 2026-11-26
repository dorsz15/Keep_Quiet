using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.DungeonGeneratorScripts
{
    enum Axis
    {
        Horizontal,
        Vertical
    }
    /// <summary>
    /// This class only divides the plane into smaller chunks.
    /// In each of these chunks another class will generate a room with
    /// none, one or two extensions.
    /// 
    /// [width, lenght]
    /// </summary>
    internal class BinarySpacePartitioning
    {
        public Room Root { get; set; }
        public List<Room> Rooms { get; set; } = new List<Room>();

        private DungeonSettings _settings;
        internal BinarySpacePartitioning(DungeonSettings settings)
        {
            _settings = settings;
        }

        internal void RunBSP()
        {
            Root = new Room(_settings.roomWidth, _settings.roomLength, new Vector2Int(0, 0));
            Rooms.Add(Root);
            GeneratePartitioning(Root, 0);
        }
        private void GeneratePartitioning(Room currentRoom, int currentDepth)
        {
            //check if it's even possible to make a new partition
            bool feasiblePartitionWidth = currentRoom.Width / 2.0 >= _settings.minRoomWidth;
            bool feasiblePartitionLength = currentRoom.Length / 2.0 >= _settings.minRoomLength;

            bool canMakePartition = currentDepth < _settings.maxIterations && (
                                    feasiblePartitionLength || feasiblePartitionWidth);

            //decide whether or not to make a new partition 70:30 chance
            bool randomChoiceMakePartition = DecideToMakePartition(currentDepth);

            if (!canMakePartition || !randomChoiceMakePartition)
            {
                Rooms.Add(currentRoom);
                return;
            }

            //choose an axis
            Axis axis = HandleAxisChoice(feasiblePartitionWidth, feasiblePartitionLength);

            //make partition
            Room leftChild = MakeChild(axis, currentRoom, true);
            Room rightChild = MakeChild(axis, currentRoom, false);

            foreach(Room room in new[] { leftChild, rightChild })
            {
                room.Parent = currentRoom;
                currentRoom.Children.Add(room);
            }

            currentDepth++;

            //reccurence
            GeneratePartitioning(leftChild, currentDepth);
            GeneratePartitioning(rightChild, currentDepth);

            return;
        }

        private Axis ChooseAxis()
        {
            return UnityEngine.Random.Range(0, 2) == 0 ? Axis.Horizontal : Axis.Vertical;
        }

        private Axis HandleAxisChoice(bool feasiblePartitionWidth, bool feasiblePartitionLength)
        {
            Axis axis = ChooseAxis();
            if (feasiblePartitionWidth && !feasiblePartitionLength) axis = Axis.Horizontal;
            if (!feasiblePartitionWidth && feasiblePartitionLength) axis = Axis.Vertical;

            return axis;
        }

        private bool DecideToMakePartition(int currentDepth)
        {
            bool randomChoiceMakePartition = UnityEngine.Random.Range(0, 10) < 7;

            if (currentDepth < _settings.minIterations)
            {
                randomChoiceMakePartition = true;
            }

            return randomChoiceMakePartition;
        }

        private Room MakeChild(Axis axis, Room currentRoom, bool left)
        {
            if (axis == Axis.Horizontal)
            {
                int newLength = currentRoom.Length / 2;
                int newYPosition = left ? newLength : 0;
                Vector2Int newBottomLeftCorner = new Vector2Int(
                    currentRoom.BottomLeftCorner.x,
                    currentRoom.BottomLeftCorner.y + newYPosition);

                return new Room(currentRoom.Width, newLength, newBottomLeftCorner);
            }
            else
            {
                int newWidth = currentRoom.Width / 2;
                int newXPosition = left ? 0 : newWidth;
                Vector2Int newBottomLeftCorner = new Vector2Int(
                    currentRoom.BottomLeftCorner.x + newXPosition,
                    currentRoom.BottomLeftCorner.y);

                return new Room(newWidth, currentRoom.Length, newBottomLeftCorner);
            }
        }
    }
}