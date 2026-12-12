using BankQueueSimulation.Helpers;
using BankQueueSimulation.Models;
using BankQueueSimulation.Services.Interfaces;
using BankQueueSimulation.ViewModels;

namespace BankQueueSimulation.Services.Classes
{
    public class SimulationService: ISimulationService
    {
        public SimulationResultViewModel RunSimulation(SimulationInputViewModel input)
        {
            if (input.NumberOfCustomers < 1)
                throw new ArgumentException("Number of customers must be positive.");

            if (input.NumberOfServers < 1)
                throw new ArgumentException("Number of servers must be positive.");

            var customers =CustomerGenerator.GenerateCustomers(input);

            var servers =GenerateServers(input.NumberOfServers);

            foreach (var customer in customers)
            {
                var server = SelectServer(servers);

                ProcessCustomer(customer, server);
            }

            int totalRunTime = customers.Max(c => c.ServiceEndTime);

            CalculateServerStatistics( servers, totalRunTime);

            var result = new SimulationResultViewModel
            {
                Customers = customers,
                Servers = servers,
                TotalRunTime = totalRunTime
            };

            CalculatePerformanceMeasures(result, input);

            return result;
        }

        private List<Server> GenerateServers(int numberOfServers)
        {
            return Enumerable.Range(1, numberOfServers)
                .Select(id => new Server
                {
                    Id = id,
                    AvailableAt = 0
                })
                .ToList();
        }

        private Server SelectServer(List<Server> servers)
        {
            return servers
                .OrderBy(s => s.AvailableAt)
                .ThenBy(s => s.Id)
                .First();
        }

        private void ProcessCustomer(Customer customer, Server server)
        {
            customer.ServerId = server.Id;

            customer.ServiceBeginTime = Math.Max(customer.ArrivalTime, server.AvailableAt);

            customer.ServiceEndTime =customer.ServiceBeginTime + customer.ServiceTime;

            customer.ServerIdleTime = Math.Max(0,customer.ServiceBeginTime -server.AvailableAt);

            server.AvailableAt = customer.ServiceEndTime;

            server.TotalBusyTime += customer.ServiceTime;

            server.CustomersServed++;
        }

        private void CalculateServerStatistics( List<Server> servers, int totalRunTime)
        {
            foreach (var server in servers)
            {
                server.TotalIdleTime = totalRunTime - server.TotalBusyTime;

                server.Utilization =(double)server.TotalBusyTime /totalRunTime;
            }
        }

        private void CalculatePerformanceMeasures(SimulationResultViewModel result,SimulationInputViewModel input)
        {
            var customers = result.Customers;
            var servers = result.Servers;

            int numberOfCustomers = customers.Count;
            int numberOfServers = servers.Count;
            int totalRunTime = result.TotalRunTime;

            // Total values

            result.TotalWaitingTime = customers.Sum(c => c.WaitingTime);

            result.TotalServiceTime = customers.Sum(c => c.ServiceTime);

            result.TotalTimeInSystem = customers.Sum(c => c.TimeInSystem);

            result.TotalIdleTime = servers.Sum(s => s.TotalIdleTime);

            result.CustomersWhoWaited = customers.Count(c => c.WaitingTime > 0);

            // Average values

            result.AverageWaitingTime = (double)result.TotalWaitingTime / numberOfCustomers;

            result.AverageServiceTime = (double)result.TotalServiceTime / numberOfCustomers;

            result.AverageTimeInSystem = (double)result.TotalTimeInSystem / numberOfCustomers;

            result.AverageInterarrivalTime = numberOfCustomers > 1 ? (double)customers.Sum(c => c.InterarrivalTime)/ (numberOfCustomers - 1) : 0;

            result.AverageWaitingTimeOfThoseWhoWait = result.CustomersWhoWaited > 0 ? (double)result.TotalWaitingTime / result.CustomersWhoWaited : 0;

            // Probabilities

            result.ProbabilityOfWaiting = (double)result.CustomersWhoWaited / numberOfCustomers;

            // Server performance

            result.OverallUtilization = (double)result.TotalServiceTime / (numberOfServers * totalRunTime);

            result.IdleProbability = (double)result.TotalIdleTime / (numberOfServers * totalRunTime);

            // Queue performance

            result.AverageQueueLength =(double)result.TotalWaitingTime / totalRunTime;

            result.AverageCustomersInSystem = (double)result.TotalTimeInSystem / totalRunTime;

            // Cost calculation (per hour)

            result.TotalCost = input.ServerCost * numberOfServers + input.CustomerCost * result.AverageCustomersInSystem;
        }
    }
}
