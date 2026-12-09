using pr12.Models;

namespace pr12.Services
{
    public class ItemFactory
    {
        private readonly GameRandom random;

        private readonly string[] weaponNames =
        {
            "Кинжал", "Короткий меч", "Боевой топор", "Посох огня", "Копьё"
        };

        private readonly string[] armorNames =
        {
            "Кожаный доспех", "Кольчуга", "Стальные латы", "Мантия мага", "Щит"
        };

        public ItemFactory(GameRandom random)
        {
            this.random = random;
        }

        public Item CreateLoot()
        {
            int type = random.Next(0, 3);

            if (type == 0)
            {
                return new Item(ItemType.Potion, "Зелье лечения", 0);
            }

            if (type == 1)
            {
                string name = weaponNames[random.Next(0, weaponNames.Length)];
                int bonus = random.Next(3, 9);
                return new Item(ItemType.Weapon, name, bonus);
            }

            string armorName = armorNames[random.Next(0, armorNames.Length)];
            int armorBonus = random.Next(2, 8);
            return new Item(ItemType.Armor, armorName, armorBonus);
        }
    }
}
