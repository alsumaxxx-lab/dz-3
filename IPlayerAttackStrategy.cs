using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3dz
{
    internal interface IPlayerAttackStrategy
    {
        int GetPlayerDamage(int roundIndex, int playerHp, int enemyHp);
    }
}
