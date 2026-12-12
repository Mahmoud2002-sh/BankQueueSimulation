using BankQueueSimulation.Helpers;
using BankQueueSimulation.Models;
using System.ComponentModel.DataAnnotations;

namespace BankQueueSimulation.ViewModels
{
    public class SimulationInputViewModel
    {
        [Range(1, 10000)]
        public int NumberOfCustomers { get; set; } = 20;

        [Range(1, 20)]
        public int NumberOfServers { get; set; } = 2;

        [Range(0, double.MaxValue)]
        public double ServerCost { get; set; } = 100;

        [Range(0, double.MaxValue)]
        public double CustomerCost { get; set; } = 50;

        public int? RandomSeed { get; set; }

        public List<ProbabilityDistribution> InterarrivalDistribution { get; set; } = DefaultDistributions.GetInterarrivalDistribution();

        public List<ProbabilityDistribution> ServiceDistribution { get; set; } = DefaultDistributions.GetServiceDistribution();

    }
}
