namespace pr12.Models
{
    public class Skeleton : Enemy
    {
        public Skeleton()
        {
            SetStats("Скелет", 40, 10, 5);
            CritChance = 0;
            IgnoresDefense = true;
            FreezeChance = 0;
        }

        public override string ImageFile
        {
            get { return "skeleton.png"; }
        }
    }
}
