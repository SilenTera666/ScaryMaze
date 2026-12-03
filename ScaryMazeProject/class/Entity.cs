using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScaryMazeProject
{
    public abstract class Entity
    {
        private int row;
        private int column;

        public int Row { get => row; set => row = value; }
        public int Column { get => column; set => column = value; }

        public Entity(int row, int column)
        {
            this.Row = row;
            this.Column = column;
        }

        public abstract void Draw(Graphics g);
    }
}
