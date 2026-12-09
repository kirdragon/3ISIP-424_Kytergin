using System.Collections.Generic;
using pr12.Models;

namespace pr12.Services
{
    public class EnemyFactory
    {
        private readonly GameRandom random;

        public EnemyFactory(GameRandom random)
        {
            this.random = random;
        }

        public Enemy CreateRandomEnemy()
        {
            int type = random.Next(0, 3);

            if (type == 0) return new Goblin();
            if (type == 1) return new Skeleton();
            return new Mage();
        }

        public List<Enemy> CreateGroup()
        {
            int count = random.Next(1, 4);
            var enemies = new List<Enemy>();

            for (int i = 0; i < count; i++)
            {
                enemies.Add(CreateRandomEnemy());
            }

            return enemies;
        }

        public Enemy CreateBoss()
        {
            int type = random.Next(0, 4);

            switch (type)
            {
                case 0:
                    return new Boss("ВВГ", new Goblin(), 2.0, 1.5, 1.2, 0.10, 0);
                case 1:
                    return new Boss("Ковальский", new Skeleton(), 2.5, 1.3, 1.4, 0, 0);
                case 2:
                    return new Boss("Архимаг C++", new Mage(), 1.8, 1.6, 1.1, 0, 0.10);
                default:
                    return new Boss("Пестов С--", new Skeleton(), 1.3, 1.8, 0.6, 0, 0.15);
            }
        }
    }
}
