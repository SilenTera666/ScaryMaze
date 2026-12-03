using ScaryMazeProject.@class;
using ScaryMazeProject.Class;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScaryMazeProject
{
    public sealed class Player: Entity
    {
        private int Energy { get; set; } = 100;
        private int EnergyMax { get; set; } = 100;
        private int Diamonds { get; set; } = 0;
        private int Lives { get; set; } = 3;
        private bool UseDiamonds { get; set; } = false;
        private Direction CurrentDirection { get; set; } = Direction.NONE;
        private IState State { get; set; } = new NormalState();


        public Player(int row, int column): base(row, column)
        {
        }

        // recover to the maximum energy
        public void Heal()
        {
            this.Energy = this.EnergyMax;
        }

        // Lose one life
        public void LoseLife()
        {
            Maze maze = new Maze();
            this.Lives--;

            if(this.Lives <= 0)
            {
                maze.GameOver();
            }
            else if(this.Lives > 0)
            {
                Heal();
            }
        }

        public void LoseEnergy(int damage)
        {
            this.EnergyMax -= damage;
            if(this.EnergyMax <= 0)
            {
                LoseLife();
            }
        }

        public void OpenDoor(Entity entity)
        {
            Maze maze = new Maze();
            Item item = new Item();

            if (entity == item.Type.Door)
            {

            }

            if(Diamonds > 0)
            {
                this.UseDiamonds = true;
                this.Diamonds -= 10;

                maze.RemoveEntity(Row, Column);
            }
        }

        public override void Draw(Graphics g)
        {

        }
    }
}
