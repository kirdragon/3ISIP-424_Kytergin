using System;

namespace pr12.Models
{
    public class Boss : Enemy
    {
        private readonly string imageFile;

        public Boss(string name, Enemy baseEnemy, double healthMultiplier, double attackMultiplier,
            double defenseMultiplier, double extraCrit, double extraFreeze)
        {
            SetStats(
                "БОСС: " + name,
                (int)Math.Round(baseEnemy.MaxHealth * healthMultiplier),
                (int)Math.Round(baseEnemy.Attack * attackMultiplier),
                (int)Math.Round(baseEnemy.Defense * defenseMultiplier));

            CritChance = baseEnemy.CritChance + extraCrit;
            IgnoresDefense = baseEnemy.IgnoresDefense;
            FreezeChance = baseEnemy.FreezeChance + extraFreeze;
            imageFile = baseEnemy.ImageFile;
        }

        public override string ImageFile
        {
            get { return imageFile; }
        }
    }
}
