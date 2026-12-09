using System;

namespace pr12.Models
{
    public class Player
    {
        public int MaxHealth { get; private set; }
        public int Health { get; private set; }

        public Item Weapon { get; set; }
        public Item Armor { get; set; }

        public bool IsFrozen { get; set; }
        public bool IsDefending { get; set; }

        public int Attack
        {
            get { return 8 + (Weapon == null ? 0 : Weapon.Bonus); }
        }

        public int Defense
        {
            get { return Armor == null ? 0 : Armor.Bonus; }
        }

        public bool IsAlive
        {
            get { return Health > 0; }
        }

        public Player()
        {
            MaxHealth = 100;
            Health = MaxHealth;

            Weapon = new Item(ItemType.Weapon, "Ржавый меч", 3);
            Armor = new Item(ItemType.Armor, "Тканевая рубаха", 2);
        }

        public void TakeDamage(int damage)
        {
            Health = Math.Max(0, Health - damage);
        }

        public void HealFull()
        {
            Health = MaxHealth;
        }
    }
}
