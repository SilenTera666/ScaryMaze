using ScaryMazeProject;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace ScaryMazeProject
{
    public sealed class Player: Entity
    {
        public int Energy { get; set; } = 100;
        public int EnergyMax { get; set; } = 100;
        public int Diamonds { get; set; } = 0;
        public int Lives { get; set; } = 3;
        public bool UseDiamonds { get; set; } = false;
        public Direction CurrentDirection { get; set; } = Direction.NONE;
        public IState State { get; set; } = NormalState.Instance;

        // delegate event
        public delegate void GameEvent();

        // Game events
        public event GameEvent WinnerEvent;
        public event GameEvent OverEvent;


        public Player(int row, int column): base(row, column)
        {
            // Initialized Game events
            if(WinnerEvent != null)
            {
                WinnerEvent += Player_WinnerEvent;// ?
            }

            if(OverEvent != null)
            {
                OverEvent += LoseLife;
            }

        }

        private void Player_WinnerEvent()
        {
            throw new NotImplementedException();
        }

        // Move Player to next row and column
        public void Move(int nextRow, int nextColumn)
        {
            Row = nextRow;
            Column = nextColumn;

            Player player = new Player(nextRow, nextColumn);
            Maze maze = new Maze();

            player.Move(nextRow, nextColumn);
            player.LoseEnergy(5);

            Entity award = new Item(nextRow, nextColumn, ItemType.Award);

            Entity? entity = null;
            // Implemented for Award
            CheckMazeBounds(entity, nextRow, nextColumn);

            if (entity == award)
            {
                WinnerEvent.Invoke();
            }
            
        }

        public Point GetVelocity(int nextRow, int nextColumn)
        {
            return new Point(Row * nextRow, Column * nextColumn);
        }

        // recover to the maximum energy
        public void Heal()
        {
            Energy = EnergyMax;
        }

        // Lose one life
        public void LoseLife()
        {
            Maze maze = new Maze();
            Lives--;

            if(this.Lives <= 0)
            {
                OverEvent.Invoke();
            }
            else if(Lives > 0)
            {
                Heal();
            }
        }

        // Lose energy
        public void LoseEnergy(int damage)
        {
            // Lose a life when energy reaches zero
            Energy -= damage;
            if(Energy <= 0)
            {
                LoseLife();
            }

            if(Row > 0 && Column > 0)
            {
                Energy -= damage;
            }
        }

        // remove door once conditions are met (10 or more diamonds)
        public void OpenDoor(Entity entity)
        {
            Maze maze = new Maze();
            entity = new Item(Row, Column, ItemType.Door);

            if (CanPassThrough(entity, Row, Column) is true && Diamonds >= 10)
            {
                UseDiamonds = true;
                Diamonds -= 10;
                maze.RemoveEntity(entity.Row, entity.Column);
            }
            else
            {
                UseDiamonds = false;
            }
        }

        // Draw the Player image
        public override void Draw(Graphics g)
        {
            System.Drawing.Image playerImg = System.Drawing.Image.FromFile("player.png");
            g.DrawImage(playerImg, Column * 40, Row * 40, 40, 40);
        }

        // Return true if certain objects can be passed through
        public bool CanPassThrough(Entity? entity, int newRow, int newCol)
        {
            Maze maze = new Maze();
            Entity? next = null;

            Item wall = new Item(newRow, newCol, ItemType.Door);

            CheckMazeBounds(next, newRow, newCol);

            if (next == entity)
            {
                return true;
            }
            else if(next == wall)
            {
                return false;
            }

            return false;
        }

        // Main method to identify the identity of the Entity in the Player Class
        public void CheckMazeBounds(Entity entity, int nextRow, int nextColumn)
        {
            Maze maze = new Maze();
            Item wall = new Item(Row, Column, ItemType.Wall);

            foreach (Entity next in maze.Entities)
            {
                if (next.Row == nextRow && next.Column == nextColumn)
                {
                    entity = next;
                    break;
                }
            }
        }
    }
}
