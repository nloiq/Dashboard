using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Dashboard.Utilities;
using Dashboard.ViewModels.SE;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Dashboard.Controllers
{

      [Route("SE/[action]")]
    public class SEController : Controller
    {
        private readonly ILogger<SEController> _logger;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public SEController(ILogger<SEController> logger, IWebHostEnvironment webHostEnvironment)
        {
            _logger = logger;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult TuningGuide()
        {
            var model = new SETuningGuideModel();
            model.OnGet();
            return View(model);
        }
        public IActionResult SDRM()
        {
            var model = new SETuningGuideModel();
            return View(model);
        }

        [HttpPost]
        public IActionResult SearchPdf([FromBody] PdfSearchRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.Parameter) || string.IsNullOrEmpty(request.PdfPath))
                {
                    return Json(new { success = false, message = "Invalid request parameters" });
                }

                var pdfFullPath = Path.Combine(_webHostEnvironment.WebRootPath, request.PdfPath.TrimStart('/'));
                if (!System.IO.File.Exists(pdfFullPath))
                {
                    return Json(new { success = false, message = "PDF file not found" });
                }

                var helper = new PdfSearchHelper(_logger);
                var results = helper.SearchPdf(pdfFullPath, request.Parameter);
                
                if (results.Count > 0)
                {
                    return Json(new
                    {
                        success = true,
                        results = results.Select(r => new
                        {
                            content = r.Content,
                            pageNumber = r.PageNumber,
                            fileName = Path.GetFileName(pdfFullPath)
                        }).ToList()
                    });
                }
                else
                {
                    return Json(new { success = false, message = "Parameter not found in PDF" });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching PDF");
                return Json(new { success = false, message = "An error occurred while searching the PDF" });
            }
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }
    }
}