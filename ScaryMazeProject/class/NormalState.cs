using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScaryMazeProject
{
    public sealed class NormalState: IState
    {
        private NormalState()
        {
        }

        public static NormalState Instance { get; } = new NormalState();

        // Restore all of the player's energy to max
        public void EatApple(Player player)
        {
            player.Energy = player.EnergyMax;
        }

        // Regular value of a diamond
        public void TakeDiamond(Player player)
        {
            player.Diamonds += 1;
        }
        
        // Lose life in normal state
        public void HitGhost(Player player)
        {
            player.LoseLife();
        }
    }
}
