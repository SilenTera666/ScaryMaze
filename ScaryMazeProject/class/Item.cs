using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Text;

namespace ScaryMazeProject
{
    public sealed class Item: Entity
    {
        private string imageFile = null;
        private ItemType type;
        public string ImageFile { get => imageFile; set => imageFile = value; }
        public ItemType Type { get => type; set => type = value; }
        
        // Initialize the ItemType
        public Item(int row, int column, ItemType type): base(row, column)
        {
            Type = type;
        }

        // Draw the Item in question depending on the ItemType
        public override void Draw(Graphics g)
        {
            switch(Type)
            {
                case ItemType.Apple:
                    ImageFile = "apple.png";
                    Image appleImg = Image.FromFile(ImageFile);
                    g.DrawImage(appleImg, Column * 32, Row * 32, 32, 32);
                    break;
                case ItemType.Diamond:
                    ImageFile = "diamond.png";
                    Image diamondImg = Image.FromFile(ImageFile);
                    g.DrawImage(diamondImg, Column * 32, Row * 32, 32, 32);
                    break;
                case ItemType.Wall:
                    ImageFile = "brickwall.png";
                    Image wallImg = Image.FromFile(ImageFile);
                    g.DrawImage(wallImg, Column * 46, Row * 46, 46, 46);
                    break;
                case ItemType.Door:
                    ImageFile = "door.png";
                    Image doorImg = Image.FromFile(ImageFile);
                    g.DrawImage(doorImg, Column * 46, Row * 46, 46, 46);
                    break;
                case ItemType.Award:
                    ImageFile = "award.png";
                    Image awardImg = Image.FromFile(ImageFile);
                    g.DrawImage(awardImg, Column * 32, Row * 32, 32, 32);
                    break;
                default:
                    throw new InvalidOperationException("Invalid Item Type");
            }
        }
    }
}
