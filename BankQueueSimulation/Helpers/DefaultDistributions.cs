using BankQueueSimulation.Models;

namespace BankQueueSimulation.Helpers
{
    public class DefaultDistributions
    {
        public static List<ProbabilityDistribution>GetInterarrivalDistribution()
        {
            return Enumerable.Range(1, 8)
                .Select(time => new ProbabilityDistribution
                {
                    Time = time,
                    Probability = 0.125m
                })
                .ToList();
        }

        public static List<ProbabilityDistribution>
            GetServiceDistribution()
        {
            return new List<ProbabilityDistribution>
            {
                new() { Time = 1, Probability = 0.10m },
                new() { Time = 2, Probability = 0.20m },
                new() { Time = 3, Probability = 0.30m },
                new() { Time = 4, Probability = 0.25m },
                new() { Time = 5, Probability = 0.10m },
                new() { Time = 6, Probability = 0.05m }
            };
        }
    }
}
