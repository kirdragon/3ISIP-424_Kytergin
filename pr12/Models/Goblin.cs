namespace pr12.Models
{
    public class Goblin : Enemy
    {
        public Goblin()
        {
            SetStats("Гоблин", 30, 12, 3);
            CritChance = 0.20;
            IgnoresDefense = false;
            FreezeChance = 0;
        }

        public override string ImageFile
        {
            get { return "goblin.png"; }
        }
    }
}
