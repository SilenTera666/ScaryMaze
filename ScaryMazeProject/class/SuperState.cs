using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScaryMazeProject
{
    public sealed class SuperState: IState
    {
        private SuperState()
        {
        }

        public static SuperState Instance = new SuperState();

        // Restore the player's energy to max
        public void EatApple(Player player)
        {
            player.Energy = player.EnergyMax;
        }

        // Double the value
        public void TakeDiamond(Player player)
        {
            player.Diamonds += 2;
        }

        // Lose protection in Super state
        public void HitGhost(Player player)
        {
            player.State = NormalState.Instance;
        }
    }
}
