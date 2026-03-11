using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Pdf.Canvas.Parser.Listener;
using System.Text.RegularExpressions;
using System.IO;

namespace Dashboard.Controllers
{
    [Route("ESA/[action]")]
    public class ESAController : Controller
    {
        private readonly ILogger<ESAController> _logger;
        private readonly IWebHostEnvironment _environment;

        public ESAController(ILogger<ESAController> logger, IWebHostEnvironment environment)
        {
            _logger = logger;
            _environment = environment;
        }

        public IActionResult SDRM()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SearchPdf([FromBody] PdfSearchRequest request)
        {
            return PerformPdfSearch(request);
        }

        private IActionResult PerformPdfSearch(PdfSearchRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.Parameter) || string.IsNullOrEmpty(request.PdfPath))
                {
                    return Json(new { success = false, message = "Invalid request parameters" });
                }

                var pdfFullPath = Path.Combine(_environment.WebRootPath, request.PdfPath.TrimStart('/'));
                
                if (!System.IO.File.Exists(pdfFullPath))
                {
                    return Json(new { success = false, message = "PDF file not found" });
                }

                var results = SearchPdfForAllOccurrences(pdfFullPath, request.Parameter);
                
                if (results.Count > 0)
                {
                    return Json(new 
                    { 
                        success = true, 
                        results = results.Select(r => new {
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

        private List<PdfSearchResult> SearchPdfForAllOccurrences(string pdfPath, string parameter)
        {
            var results = new List<PdfSearchResult>();

            try
            {
                using (PdfReader reader = new PdfReader(pdfPath))
                using (PdfDocument pdfDoc = new PdfDocument(reader))
                {
                    int totalPages = pdfDoc.GetNumberOfPages();
                    
                    for (int i = 1; i <= totalPages; i++)
                    {
                        var page = pdfDoc.GetPage(i);
                        string pageText = PdfTextExtractor.GetTextFromPage(page, new LocationTextExtractionStrategy());
                        
                        int searchIndex = 0;
                        while (searchIndex < pageText.Length)
                        {
                            var index = pageText.IndexOf(parameter, searchIndex, StringComparison.OrdinalIgnoreCase);
                            if (index == -1) break;
                            
                            var context = ExtractCompleteSection(pageText, parameter, index);
                            
                            if (!results.Any(r => r.Content.Trim() == context.Trim() && r.PageNumber == i))
                            {
                                results.Add(new PdfSearchResult
                                {
                                    Found = true,
                                    Content = context.Trim(),
                                    PageNumber = i
                                });
                            }
                            
                            searchIndex = index + parameter.Length;
                            
                            if (results.Count(r => r.PageNumber == i) >= 3) break;
                        }
                        
                        if (results.Count >= 10) break;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reading PDF");
            }

            return results;
        }

        private string ExtractCompleteSection(string fullText, string parameter, int paramIndex)
        {
            if (paramIndex == -1) return "";

            var startIndex = paramIndex;
            for (int i = paramIndex - 1; i >= Math.Max(0, paramIndex - 1000); i--)
            {
                if (fullText[i] == '\n' && i > 0)
                {
                    var lineStart = i + 1;
                    var lineEnd = fullText.IndexOf('\n', lineStart);
                    if (lineEnd > lineStart && lineEnd - lineStart < 50)
                    {
                        var line = fullText.Substring(lineStart, Math.Min(50, lineEnd - lineStart)).Trim();
                        if (Regex.IsMatch(line, @"^[A-Z0-9_]{2,20}\s*-?\s*"))
                        {
                            startIndex = lineStart;
                            break;
                        }
                    }
                }
            }

            var endIndex = Math.Min(fullText.Length, paramIndex + 1000);
            for (int i = paramIndex + parameter.Length; i < Math.Min(fullText.Length, paramIndex + 1000); i++)
            {
                if (fullText[i] == '\n' && i < fullText.Length - 1)
                {
                    var nextLineStart = i + 1;
                    var nextLineEnd = fullText.IndexOf('\n', nextLineStart);
                    if (nextLineEnd > nextLineStart)
                    {
                        var line = fullText.Substring(nextLineStart, Math.Min(50, nextLineEnd - nextLineStart)).Trim();
                        if (Regex.IsMatch(line, @"^[A-Z0-9_]{2,20}\s*-?\s*") && !line.Contains(parameter, StringComparison.OrdinalIgnoreCase))
                        {
                            endIndex = i;
                            break;
                        }
                    }
                }
            }

            var section = fullText.Substring(startIndex, endIndex - startIndex);
            return section;
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }
    }
}