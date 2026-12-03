using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScaryMazeProject
{
    public interface IState
    {
        void EatApple();
        void TakeDiamond();
        void HitGhost();
    }
}
