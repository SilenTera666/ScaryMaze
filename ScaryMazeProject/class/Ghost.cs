using System;
using System.Collections.Generic;
using System.Text;

namespace ScaryMazeProject
{
    public sealed class Ghost: Entity
    {
        public Ghost(int row, int column): base(row, column)
        {
        }

        public override void Draw(Graphics g)
        {
            Image ghostImg = Image.FromFile("ghost.png");
            g.DrawImage(ghostImg, Column * 40, Row * 40, 40, 40);
        }

        public void Hide()
        {
            Maze maze = new Maze();
            Ghost ghost = new Ghost(Row, Column);
            maze.Entities.Remove(ghost);
        }

        public void Show()
        {
            Maze maze = new Maze();
            Ghost ghost = new Ghost(Row, Column);
            maze.Entities.Add(ghost);
        }
    }
}
