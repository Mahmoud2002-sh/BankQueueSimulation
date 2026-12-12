namespace BankQueueSimulation.ViewModels
{
    public class SimulationPageViewModel
    {
        public SimulationInputViewModel Input { get; set; } = new();
        
        public SimulationResultViewModel? Result { get; set; }
    }
}
