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
    [Route("AGC/[action]")]
    public class AGCController : Controller
    {
        private readonly ILogger<AGCController> _logger;
        private readonly IWebHostEnvironment _environment;

        public AGCController(ILogger<AGCController> logger, IWebHostEnvironment environment)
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
            try
            {
                if (string.IsNullOrEmpty(request.Parameter) || string.IsNullOrEmpty(request.PdfPath))
                {
                    return Json(new { success = false, message = "Invalid request parameters" });
                }

                // Build full path to PDF
                var pdfFullPath = Path.Combine(_environment.WebRootPath, request.PdfPath.TrimStart('/'));
                
                if (!System.IO.File.Exists(pdfFullPath))
                {
                    return Json(new { success = false, message = "PDF file not found" });
                }

                // Search PDF for all occurrences of parameter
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
                        
                        // Find all occurrences on this page
                        int searchIndex = 0;
                        while (searchIndex < pageText.Length)
                        {
                            var index = pageText.IndexOf(parameter, searchIndex, StringComparison.OrdinalIgnoreCase);
                            if (index == -1) break;
                            
                            // Extract context around this occurrence
                            var context = ExtractCompleteSection(pageText, parameter, index);
                            
                            // Check if we already have this exact content (to avoid duplicates)
                            if (!results.Any(r => r.Content.Trim() == context.Trim() && r.PageNumber == i))
                            {
                                results.Add(new PdfSearchResult
                                {
                                    Found = true,
                                    Content = context.Trim(),
                                    PageNumber = i
                                });
                            }
                            
                            // Move search position forward
                            searchIndex = index + parameter.Length;
                            
                            // Limit to avoid too many results from same page
                            if (results.Count(r => r.PageNumber == i) >= 3) break;
                        }
                        
                        // Limit total results to avoid overwhelming the user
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
            // Use the provided paramIndex instead of searching
            if (paramIndex == -1) return "";

            // Try to find the start of the section (look for previous parameter or section header)
            var startIndex = paramIndex;
            for (int i = paramIndex - 1; i >= Math.Max(0, paramIndex - 1000); i--)
            {
                if (fullText[i] == '\n' && i > 0)
                {
                    // Check if this line looks like a parameter name (short alphanumeric)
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

            // Find the end of the section (look for next parameter or significant gap)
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

    public class PdfSearchRequest
    {
        public string Parameter { get; set; } = "";
        public string PdfPath { get; set; } = "";
    }

    public class PdfSearchResult
    {
        public bool Found { get; set; }
        public string Content { get; set; } = "";
        public int PageNumber { get; set; }
    }
}