namespace BankQueueSimulation.Models
{
    public class Customer
    {
        public int Id { get; set; }

        public int? InterarrivalRandomNumber { get; set; }

        public int InterarrivalTime { get; set; }

        public int ArrivalTime { get; set; }

        public int ServiceRandomNumber { get; set; }

        public int ServiceTime { get; set; }

        public int ServerId { get; set; }

        public int ServiceBeginTime { get; set; }

        public int ServiceEndTime { get; set; }

        public int WaitingTime => ServiceBeginTime - ArrivalTime;

        public int TimeInSystem => ServiceEndTime - ArrivalTime;

        public int ServerIdleTime { get; set; }
    }
}
