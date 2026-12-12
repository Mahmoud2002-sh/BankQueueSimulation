using BankQueueSimulation.Models;

namespace BankQueueSimulation.Helpers
{
    public class RandomTimeGenerator
    {
        private readonly Random _random;

        public RandomTimeGenerator(int? seed = null)
        {
            _random = seed.HasValue? new Random(seed.Value): new Random();
        }

        public (int RandomNumber, int Time) Generate(List<ProbabilityDistribution> distributions,int randomNumberRange)
        {
            int randomNumber = _random.Next(1, randomNumberRange + 1);

            var distribution = distributions.First(d =>randomNumber >= d.RandomNumberFrom &&randomNumber <= d.RandomNumberTo);

            return (randomNumber, distribution.Time);
        }
    }
}
