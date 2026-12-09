using System;
using pr12.Models;

namespace pr12.Services
{
    public class EnemyAttackResult
    {
        public bool Dodged { get; set; }
        public bool Critical { get; set; }
        public bool Frozen { get; set; }
        public int Damage { get; set; }
    }

    public class CombatService
    {
        private readonly GameRandom random;

        public CombatService(GameRandom random)
        {
            this.random = random;
        }

        public int AttackEnemy(Player player, Enemy enemy)
        {
            int damage = Math.Max(1, player.Attack - enemy.Defense);
            enemy.TakeDamage(damage);
            return damage;
        }

        public EnemyAttackResult EnemyAttack(Enemy enemy, Player player, bool playerDefended)
        {
            var result = new EnemyAttackResult();

            if (playerDefended && random.Chance(0.40))
            {
                result.Dodged = true;
                return result;
            }

            int damage = enemy.Attack;

            if (random.Chance(enemy.CritChance))
            {
                damage *= 2;
                result.Critical = true;
            }

            if (playerDefended && !enemy.IgnoresDefense)
            {
                int blockPercent = random.Next(70, 101);
                int block = (int)Math.Round(player.Defense * blockPercent / 100.0);
                damage = Math.Max(0, damage - block);
            }

            if (damage > 0)
            {
                player.TakeDamage(damage);
            }

            result.Damage = damage;

            if (random.Chance(enemy.FreezeChance))
            {
                player.IsFrozen = true;
                result.Frozen = true;
            }

            return result;
        }
    }
}
