using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3dz
{
    public delegate void DamageModifier(ref int damage, DamageContext context);

    public class PlayerDamagePipeline
    {
        public event DamageModifier Modifiers;

        public void Apply(ref int damage, DamageContext context)
        {
            Modifiers?.Invoke(ref damage, context);
        }

        public static void ApplyBonusIfEnemyLow(ref int damage, DamageContext context)
        {
            if (context.EnemyHpBefore < 30)
            {
                damage += 5;
            }
        }

        public static void ApplyPenaltyIfPlayerLow(ref int damage, DamageContext context)
        {
            if (context.PlayerHp < 40)
            {
                damage -= 3;
                if (damage < 1)
                    damage = 1;
            }
        }
    }
}
