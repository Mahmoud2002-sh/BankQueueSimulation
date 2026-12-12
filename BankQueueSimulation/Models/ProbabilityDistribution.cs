namespace BankQueueSimulation.Models
{
    public class ProbabilityDistribution
    {
        public int Time { get; set; }

        public decimal Probability { get; set; }

        public decimal CumulativeProbability { get; set; }

        public int RandomNumberFrom { get; set; }

        public int RandomNumberTo { get; set; }
    }
}
