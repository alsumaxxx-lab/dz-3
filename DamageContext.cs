using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3dz
{
    public class DamageContext
    {
        public int Round { get; }
        public int EnemyHpBefore { get; }
        public int PlayerHp { get; }
        public int Strength { get; }

        public DamageContext(int round, int enemyHpBefore, int playerHp, int strength)
        {
            Round = round;
            EnemyHpBefore = enemyHpBefore;
            PlayerHp = playerHp;
            Strength = strength;
        }

    }
}
