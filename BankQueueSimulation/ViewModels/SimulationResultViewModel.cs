using BankQueueSimulation.Models;

namespace BankQueueSimulation.ViewModels
{
    public class SimulationResultViewModel
    {
        public List<Customer> Customers { get; set; } = new();

        public List<Server> Servers { get; set; } = new();

        public int TotalRunTime { get; set; }

        public int TotalWaitingTime { get; set; }

        public int TotalServiceTime { get; set; }

        public int TotalTimeInSystem { get; set; }

        public int TotalIdleTime { get; set; }

        public int CustomersWhoWaited { get; set; }

        public double AverageWaitingTime { get; set; }

        public double AverageServiceTime { get; set; }

        public double AverageInterarrivalTime { get; set; }

        public double AverageTimeInSystem { get; set; }

        public double AverageWaitingTimeOfThoseWhoWait { get; set; }

        public double ProbabilityOfWaiting { get; set; }

        public double OverallUtilization { get; set; }

        public double IdleProbability { get; set; }

        public double AverageQueueLength { get; set; }

        public double AverageCustomersInSystem { get; set; }

        public double TotalCost { get; set; }
    }
}
