using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3dz
{
    internal class Program
    {
        private const int MaxPlayerHp = 100;
        private const int StartPlayerHp = 100;
        private const int StartEnemyHp = 100;
        private const int PlayerStrength = 5;

        private static int _playerHp = StartPlayerHp;
        private static int _enemyHp = StartEnemyHp;
        private static int _round = 1;

        private static readonly LightPlayerAttackStrategy LightStrategy = new LightPlayerAttackStrategy();
        private static readonly HeavyPlayerAttackStrategy HeavyStrategy = new HeavyPlayerAttackStrategy(PlayerStrength, 2);

        private static IEnemyAttackStrategy _currentEnemyStrategy;
        private static bool _hasSwitchedToCareful = false;
        private static bool _hasSwitchedToRandom = false;

        private static PlayerDamagePipeline _damagePipeline;
        private static bool _useLevel2 = false;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            if (_useLevel2)
            {
                _damagePipeline = new PlayerDamagePipeline();
                _damagePipeline.Modifiers += PlayerDamagePipeline.ApplyBonusIfEnemyLow;
                _damagePipeline.Modifiers += PlayerDamagePipeline.ApplyPenaltyIfPlayerLow;
            }

            _currentEnemyStrategy = new AggressiveEnemyStrategy();

            while (true)
            {
                ShowStatusAndMenu();

                string input = Console.ReadLine();
                if (!int.TryParse(input, out int choice))
                {
                    Console.WriteLine("Неверный ввод");
                    continue;
                }

                if (choice == 0)
                {
                    return;
                }
                else if (choice == 4)
                {
                    ShowState();
                    continue;
                }
                else if (choice < 1 || choice > 3)
                {
                    Console.WriteLine("Неверный ввод");
                    continue;
                }

                int playerDamage = 0;
                string attackType = "";

                if (choice == 1)
                {
                    playerDamage = LightStrategy.GetPlayerDamage(_round, _playerHp, _enemyHp);
                    attackType = "лёгкий удар";
                }
                else if (choice == 2)
                {
                    playerDamage = HeavyStrategy.GetPlayerDamage(_round, _playerHp, _enemyHp);
                    attackType = $"тяжёлый удар (база 12 + Сила×2 = {playerDamage})";
                }
                else if (choice == 3)
                {
                    _playerHp += 5;
                    if (_playerHp > MaxPlayerHp)
                        _playerHp = MaxPlayerHp;
                    Console.WriteLine("Игрок отдыхает и восстанавливает 5 HP.");
                }

                if (choice == 1 || choice == 2)
                {
                    int originalDamage = playerDamage;

                    if (_useLevel2)
                    {
                        var context = new DamageContext(_round, _enemyHp, _playerHp, PlayerStrength);
                        _damagePipeline.Apply(ref playerDamage, context);
                        if (playerDamage != originalDamage)
                        {
                            Console.WriteLine($"Исходный урон: {originalDamage}, после модификации: {playerDamage}");
                        }
                    }

                    _enemyHp -= playerDamage;
                    Console.WriteLine($"Игрок наносит {attackType}. Урон: {playerDamage}");
                }

                if (_enemyHp <= 0)
                {
                    Console.WriteLine($"\nПОБЕДА! Игрок победил! Финальный раунд: {_round}");
                    return;
                }

                if (!_hasSwitchedToRandom && _enemyHp < 25)
                {
                    _currentEnemyStrategy = new RandomEnemyStrategy();
                    _hasSwitchedToRandom = true;
                    _hasSwitchedToCareful = true;
                }
                else if (!_hasSwitchedToCareful && _enemyHp < 50)
                {
                    _currentEnemyStrategy = new CarefulEnemyStrategy();
                    _hasSwitchedToCareful = true;
                }

                int enemyDamage = _currentEnemyStrategy.GetEnemyDamage(_round, _enemyHp, _playerHp);
                _playerHp -= enemyDamage;
                Console.WriteLine($"Противник наносит {enemyDamage} урона.");

                if (_playerHp <= 0)
                {
                    Console.WriteLine($"\nПОРАЖЕНИЕ! Противник победил! Финальный раунд: {_round}");
                    return;
                }

                _round++;
            }
        }

        static void ShowStatusAndMenu()
        {
            string strategyName = GetStrategyName();
            Console.WriteLine($"\n--- Раунд {_round} | Игрок {_playerHp} HP | Сила {PlayerStrength} | Противник {_enemyHp} HP | Стратегия: {strategyName} ---");
            Console.WriteLine("1 - Лёгкий удар");
            Console.WriteLine("2 - Тяжёлый удар");
            Console.WriteLine("3 - Отдых");
            Console.WriteLine("4 - Показать состояние");
            Console.WriteLine("0 - Выход");
            Console.Write("Ваш выбор: ");
        }

        static void ShowState()
        {
            string strategyName = GetStrategyName();
            Console.WriteLine($"Игрок: {_playerHp} HP | Противник: {_enemyHp} HP | Сила: {PlayerStrength} | Раунд: {_round} | Стратегия: {strategyName}");
        }

        static string GetStrategyName()
        {
            if (_currentEnemyStrategy is AggressiveEnemyStrategy)
                return "Aggressive";
            if (_currentEnemyStrategy is CarefulEnemyStrategy)
                return "Careful";
            if (_currentEnemyStrategy is RandomEnemyStrategy)
                return "Random";
            return "Unknown";
        }
    }
}

