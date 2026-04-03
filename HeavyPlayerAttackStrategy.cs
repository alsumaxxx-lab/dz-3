using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3dz
{
    internal class HeavyPlayerAttackStrategy : IPlayerAttackStrategy
    {
        private readonly int _baseDamage;
        private readonly int _strength;
        private readonly int _step;

        public HeavyPlayerAttackStrategy(int strength, int step)
        {
            _baseDamage = 12;
            _strength = strength;
            _step = step;
        }

        public int GetPlayerDamage(int roundIndex, int playerHp, int enemyHp)
        {
            return _baseDamage + _strength * _step;
        }
    }
}
