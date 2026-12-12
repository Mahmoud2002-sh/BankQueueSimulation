namespace BankQueueSimulation.Models
{
    public class Server
    {
        public int Id { get; set; }

        public int AvailableAt { get; set; }

        public int TotalBusyTime { get; set; }

        public int TotalIdleTime { get; set; }

        public int CustomersServed { get; set; }

        public double Utilization { get; set; }

        public double IdleProbability => 1 - Utilization;
    }
}
