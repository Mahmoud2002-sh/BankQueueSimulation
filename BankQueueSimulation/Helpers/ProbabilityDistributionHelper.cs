using BankQueueSimulation.Models;

namespace BankQueueSimulation.Helpers
{
    public static class ProbabilityDistributionHelper
    {
        public static void CalculateDistribution(List<ProbabilityDistribution> distributions,int randomNumberRange)
        {
            if (distributions.Count == 0)
                throw new ArgumentException("Distribution cannot be empty.");

            if (randomNumberRange <= 0)
                throw new ArgumentException("Invalid random number range.");

            if (distributions.Sum(d => d.Probability) != 1)
                throw new ArgumentException("Total probability must equal 1.");

            if (distributions.Any(d =>d.Probability <= 0 || d.Time <= 0))
                throw new ArgumentException("Time and probability must be positive.");

            if (distributions.Any(d => d.Probability * randomNumberRange != Math.Truncate(d.Probability * randomNumberRange)))
                throw new ArgumentException("Probability does not match random number precision.");

            decimal cumulative = 0;
            int previousUpperBound = 0;

            foreach (var distribution in distributions)
            {
                cumulative += distribution.Probability;

                distribution.CumulativeProbability = cumulative;

                distribution.RandomNumberFrom = previousUpperBound + 1;

                distribution.RandomNumberTo = (int)(cumulative * randomNumberRange);

                previousUpperBound = distribution.RandomNumberTo;
            }
        }

    }
}
