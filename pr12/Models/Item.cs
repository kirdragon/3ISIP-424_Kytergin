namespace pr12.Models
{
    public enum ItemType
    {
        Weapon,
        Armor,
        Potion
    }

    public class Item
    {
        public ItemType Type { get; set; }
        public string Name { get; set; }
        public int Bonus { get; set; }

        public Item(ItemType type, string name, int bonus)
        {
            Type = type;
            Name = name;
            Bonus = bonus;
        }

        public string ShortInfo
        {
            get
            {
                if (Type == ItemType.Weapon)
                {
                    return Name + " (атака +" + Bonus + ")";
                }

                if (Type == ItemType.Armor)
                {
                    return Name + " (защита +" + Bonus + ")";
                }

                return Name;
            }
        }

        public string ImageFile
        {
            get
            {
                if (Type == ItemType.Weapon) return "sword.png";
                if (Type == ItemType.Armor) return "armor.png";
                return "potion.png";
            }
        }
    }
}
