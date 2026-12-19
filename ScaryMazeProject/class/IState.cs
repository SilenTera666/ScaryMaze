using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScaryMazeProject
{
    public interface IState
    {
        // Restore energy
        void EatApple(Player player);
        // Increase diamond value
        void TakeDiamond(Player player);
        // Take damage
        void HitGhost(Player player);
    }
}
