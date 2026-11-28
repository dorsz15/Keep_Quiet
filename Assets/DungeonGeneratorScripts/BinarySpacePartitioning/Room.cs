using UnityEngine;

namespace Assets.DungeonGeneratorScripts
{
    internal class Room: Node
    {
        public Vector2Int BottomRightCorner => new Vector2Int(BottomLeftCorner.x + Width, BottomLeftCorner.y);
        public Vector2Int TopLeftCorner => new Vector2Int(BottomLeftCorner.x, BottomLeftCorner.y + Length);
        public Vector2Int TopRightCorner => new Vector2Int(BottomLeftCorner.x + Width, BottomLeftCorner.y + Length);
        public Vector2Int Center;


        public Vector2Int BottomLeftCorner { get; set; }
        public int Width { get; set; }
        public int Length { get; set; }

        public Vector2Int? ExtensionBottomLeftCorner { get; set; }
        public Vector2Int? ExtensionBottomRightCorner;
        public Vector2Int? ExtensionTopLeftCorner;
        public Vector2Int? ExtensionTopRightCorner;

        public Room(int width, int length, Vector2Int bottomLeftCorner)
        {
            BottomLeftCorner = bottomLeftCorner;
            Width = width;
            Length = length;
        }

        public void SetExtension(int width, int length, Vector2Int bottomLeft)
        {
            ExtensionBottomLeftCorner = bottomLeft;
            ExtensionBottomRightCorner = new Vector2Int(bottomLeft.x + width, bottomLeft.y);
            ExtensionTopLeftCorner = new Vector2Int(bottomLeft.x, bottomLeft.y + length);
            ExtensionTopRightCorner = new Vector2Int(bottomLeft.x + width, bottomLeft.y + length);
        }

        public void SetCenter()
        {
            Center = new Vector2Int(BottomLeftCorner.x + Width/2, BottomLeftCorner.y + Length/2);
        }
    }
}
