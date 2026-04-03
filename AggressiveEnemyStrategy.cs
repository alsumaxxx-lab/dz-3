using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3dz
{
    internal class AggressiveEnemyStrategy : IEnemyAttackStrategy
    {
        private const int Damage = 15;

        public int GetEnemyDamage(int roundIndex, int enemyHp, int playerHp)
        {
            return Damage;
        }
    }
}
