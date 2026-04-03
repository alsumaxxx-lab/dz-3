using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3dz
{
    internal class LightPlayerAttackStrategy : IPlayerAttackStrategy
    {
        private const int Damage = 10;

        public int GetPlayerDamage(int roundIndex, int playerHp, int enemyHp)
        {
            return Damage;
        }
    }
}
