using BankQueueSimulation.Helpers;
using BankQueueSimulation.Services.Interfaces;
using BankQueueSimulation.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace BankQueueSimulation.Controllers
{
    public class SimulationController:Controller
    {
        private readonly ISimulationService _simulationService;

        public SimulationController(ISimulationService simulationService)
        {
            _simulationService = simulationService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var model = new SimulationPageViewModel();

            ProbabilityDistributionHelper.CalculateDistribution( model.Input.InterarrivalDistribution, 1000);

            ProbabilityDistributionHelper.CalculateDistribution( model.Input.ServiceDistribution, 100);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(SimulationPageViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                model.Input.RandomSeed ??= Random.Shared.Next();

                model.Result = _simulationService.RunSimulation(model.Input);

                HttpContext.Session.SetString( "SimulationResult", JsonSerializer.Serialize(model.Result));

                ModelState.Remove("Input.RandomSeed");

                return View(model);
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);

                return View(model);
            }
        }

        [HttpGet]
        public IActionResult Visualization()
        {
            var json = HttpContext.Session.GetString("SimulationResult");

            if (string.IsNullOrEmpty(json))
                return RedirectToAction(nameof(Index));

            var result = JsonSerializer.Deserialize<SimulationResultViewModel>(json);

            if (result == null)
                return RedirectToAction(nameof(Index));

            return View("LiveSimulation", result);
        }
    }
}
