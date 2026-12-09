namespace pr12.Models
{
    public class Mage : Enemy
    {
        public Mage()
        {
            SetStats("Маг", 25, 15, 2);
            CritChance = 0;
            IgnoresDefense = false;
            FreezeChance = 0.15;
        }

        public override string ImageFile
        {
            get { return "mage.png"; }
        }
    }
}
