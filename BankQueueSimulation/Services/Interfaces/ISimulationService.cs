using BankQueueSimulation.ViewModels;

namespace BankQueueSimulation.Services.Interfaces
{
    public interface ISimulationService
    {
        SimulationResultViewModel RunSimulation(SimulationInputViewModel input);
    }
}
