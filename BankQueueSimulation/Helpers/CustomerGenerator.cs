using BankQueueSimulation.Models;
using BankQueueSimulation.ViewModels;

namespace BankQueueSimulation.Helpers
{
    public static class CustomerGenerator
    {
        public static List<Customer> GenerateCustomers(SimulationInputViewModel input)
        {
            ProbabilityDistributionHelper.CalculateDistribution(input.InterarrivalDistribution, 1000);

            ProbabilityDistributionHelper.CalculateDistribution(input.ServiceDistribution, 100);

            var generator = new RandomTimeGenerator(input.RandomSeed);

            var customers = new List<Customer>();

            int arrivalTime = 0;

            for (int i = 1; i <= input.NumberOfCustomers; i++)
            {
                var customer = new Customer
                {
                    Id = i
                };

                if (i == 1)
                {
                    customer.InterarrivalRandomNumber = null;
                    customer.InterarrivalTime = 0;
                }
                else
                {
                    var arrival = generator.Generate(input.InterarrivalDistribution,1000);

                    customer.InterarrivalRandomNumber = arrival.RandomNumber;

                    customer.InterarrivalTime = arrival.Time;
                }

                arrivalTime += customer.InterarrivalTime;

                customer.ArrivalTime = arrivalTime;

                var service = generator.Generate( input.ServiceDistribution, 100);

                customer.ServiceRandomNumber = service.RandomNumber;

                customer.ServiceTime = service.Time;

                customers.Add(customer);
            }

            return customers;
        }
    }
}
