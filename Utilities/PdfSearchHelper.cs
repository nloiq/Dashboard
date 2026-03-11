using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Pdf.Canvas.Parser.Listener;
using Microsoft.Extensions.Logging;

namespace Dashboard.Utilities
{
    public class PdfSearchHelper
    {
        private readonly ILogger _logger;

        public PdfSearchHelper(ILogger logger)
        {
            _logger = logger;
        }

        public List<PdfSearchResult> SearchPdf(string pdfPath, string parameter)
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
