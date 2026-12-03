using System;
using System.Collections.Generic;
using System.Text;

namespace ScaryMazeProject
{
    public sealed class Item: Entity
    {
        private string imageFile;
        private ItemType type;
        public string ImageFile { get => imageFile; set => imageFile = value; }
        public ItemType Type { get => type; set => type = value; }
        
        public Item(int row, int column): base(row, column)
        {
        }

        public override void Draw(Graphics g)
        {

        }
    }
}
