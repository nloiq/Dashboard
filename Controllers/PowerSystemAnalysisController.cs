using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Dashboard.Controllers
{
    [Route("[controller]")]
    public class PowerSystemAnalysisController : Controller
    {
        private readonly ILogger<PowerSystemAnalysisController> _logger;

        public PowerSystemAnalysisController(ILogger<PowerSystemAnalysisController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        [Route("PowerSystemAnalysis/Error")]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }
    }
}