using System;

namespace pr12.Models
{
    public abstract class Enemy
    {
        public string Name { get; protected set; }
        public int MaxHealth { get; protected set; }
        public int Health { get; protected set; }
        public int Attack { get; protected set; }
        public int Defense { get; protected set; }

        public double CritChance { get; protected set; }
        public bool IgnoresDefense { get; protected set; }
        public double FreezeChance { get; protected set; }

        public abstract string ImageFile { get; }

        public bool IsAlive
        {
            get { return Health > 0; }
        }

        public void TakeDamage(int damage)
        {
            Health = Math.Max(0, Health - damage);
        }

        protected void SetStats(string name, int health, int attack, int defense)
        {
            Name = name;
            MaxHealth = health;
            Health = health;
            Attack = attack;
            Defense = defense;
        }
    }
}
