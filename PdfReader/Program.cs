// See https://aka.ms/new-console-template for more information
using System;
using System.IO;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;

class Program
{
    static void Main()
    {
        string pdfPath = @"D:\\Pdfdata"; // Update with your PDF file path
        string FindWord = "invoice"; // Update with the word you want to find
            
        string[] pdfFiles = Directory.GetFiles(pdfPath, "*.pdf");

        foreach(string pdffile in pdfFiles)
        {
            int count = 0;
            using (PdfReader reader = new PdfReader(pdffile))
            {
                using (PdfDocument pdfDoc = new PdfDocument(reader))
                {
                    for (int page = 1; page <= pdfDoc.GetNumberOfPages(); page++)
                    {
                        string text = PdfTextExtractor.GetTextFromPage(pdfDoc.GetPage(page));
                        count += CountOccurrences(text, FindWord);
                    }
                }
                if (count > 0)
                {
                    Console.WriteLine($"The word '{FindWord}' was found {count} times in the file: {pdffile}");
                }
            }
        }


        Console.WriteLine("Hello, World!");
    }
    static int CountOccurrences(string text, string word)
    {
        int count = 0;
        int index = 0;
        while ((index = text.IndexOf(word, index, StringComparison.OrdinalIgnoreCase)) != -1)
        {
            count++;
            index += word.Length; // Move past the last found word
        }
        return count;
    }
}
