using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Android;

namespace Assets.DungeonGeneratorScripts
{
    enum Wall
    {
        Top,
        Bottom,
        Left,
        Right,
    }
    /// <summary>
    /// Generates rooms with extensions
    /// </summary>
    internal class RoomAreaGenerator
    {
        private DungeonSettings _settings { get; }
        public List<Room> Rooms { get; set; } = new List<Room>();

        public RoomAreaGenerator(DungeonSettings settings, List<Room> rooms)
        {
            _settings = settings;
            Rooms = rooms;
        }

        public void RunRG()
        {
            List<Room> newRooms = new List<Room>();
            foreach (Room room in Rooms)
            {
                Room newRoom = GenerateRoom(room);
                newRooms.Add(newRoom);
            }

            Rooms = newRooms;
        }

        private Room GenerateRoom(Room room)
        {
            bool hasExtension = ShouldHaveExtension();

            room = TakeOffsetIntoAccount(room);

            if (!hasExtension)
            {
                room.SetCenter();
                return room;
            }

            //get where the extension should be
            Wall wall = ChooseWall();

            //get the extension size
            int minSize = _settings.corridorWidth;
            int maxSize = (int)(0.5 * room.Length);

            if (wall == Wall.Top || wall == Wall.Bottom)
            {
                maxSize = (int)(0.5 * room.Width);
            }

            int width = GenerateExtensionSize(minSize, maxSize);
            int length = GenerateExtensionSize(minSize, maxSize);

            switch (wall)
            {
                case Wall.Top:
                    {
                        int location = UnityEngine.Random.Range(room.TopLeftCorner.x, room.TopRightCorner.x - width);
                        Vector2Int bottomLeft = new Vector2Int(location, room.TopLeftCorner.y - length);
                        room.Length = room.Length - length;
                        room.SetExtension(width, length, bottomLeft);
                        break;
                    }
                case Wall.Bottom:
                    {
                        int location = UnityEngine.Random.Range(room.BottomLeftCorner.x, room.BottomRightCorner.x - width);
                        Vector2Int bottomLeft = new Vector2Int(location, room.BottomLeftCorner.y + length);
                        room.BottomLeftCorner = new Vector2Int(room.BottomLeftCorner.x, room.BottomLeftCorner.y + length);
                        room.Length = room.Length - length;
                        room.SetExtension(width, length, bottomLeft);
                        break;
                    }
                case Wall.Left:
                    {
                        int location = UnityEngine.Random.Range(room.BottomLeftCorner.y, room.TopLeftCorner.y - length);
                        Vector2Int bottomLeft = new Vector2Int(room.BottomLeftCorner.x + width, location);
                        room.BottomLeftCorner = new Vector2Int(room.BottomLeftCorner.x + width, room.BottomLeftCorner.y);
                        room.Width = room.Width - width;
                        room.SetExtension(width, length, bottomLeft);
                        break;
                    }
                case Wall.Right:
                    {
                        int location = UnityEngine.Random.Range(room.BottomRightCorner.y, room.TopRightCorner.y - length);
                        Vector2Int bottomLeft = new Vector2Int(room.BottomRightCorner.x - width, location);
                        room.Width = room.Width - width;
                        room.SetExtension(width, length, bottomLeft);
                        break;
                    }
                default:
                    throw new ArgumentOutOfRangeException(nameof(wall));
            }
            return room;
        }

        private Room TakeOffsetIntoAccount(Room room)
        {
            room.BottomLeftCorner = new Vector2Int(room.BottomLeftCorner.x + _settings.offset, room.BottomLeftCorner.y + _settings.offset);
            room.Width = room.Width - 2 * _settings.offset;
            room.Length = room.Length - 2 * _settings.offset;

            return room;
        }

        private bool ShouldHaveExtension()
        {
            return UnityEngine.Random.Range(0, 2) == 0 ? false : true;
        }
        private Wall ChooseWall()
        {
            int choice = UnityEngine.Random.Range(0,4);
            return choice switch
            {
                0 => Wall.Bottom,
                1 => Wall.Left,
                2 => Wall.Right,
                _ => Wall.Top,
            };
        }

        private int GenerateExtensionSize(int min, int max)
        {
            return UnityEngine.Random.Range((int)min, (int)max);
        }
    }
}
