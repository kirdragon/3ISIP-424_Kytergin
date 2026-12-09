using System;

namespace pr12.Services
{
    public class GameRandom
    {
        private readonly Random random = new Random();

        public double NextDouble()
        {
            return random.NextDouble();
        }

        public int Next(int minInclusive, int maxExclusive)
        {
            return random.Next(minInclusive, maxExclusive);
        }

        public bool Chance(double probability)
        {
            return random.NextDouble() < probability;
        }
    }
}
