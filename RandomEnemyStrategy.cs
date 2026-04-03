using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3dz
{
    internal class RandomEnemyStrategy : IEnemyAttackStrategy
    {
        private readonly Random _random;
        private readonly int[] _damages = { 10, 12, 14 };

        public RandomEnemyStrategy()
        {
            _random = new Random(12345);
        }

        public int GetEnemyDamage(int roundIndex, int enemyHp, int playerHp)
        {
            int index = _random.Next(0, 3);
            return _damages[index];
        }
    }
}
