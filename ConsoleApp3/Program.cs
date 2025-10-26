using System;
using System.Drawing;
using System.IO;
using PdfiumViewer;
using Tesseract;

class Program
{
    static void Main()
    {
        string pdfPath = @"C:\Users\surya parakash\Downloads\English Kid's Story.pdf"; // your PDF file
        string tessDataPath = @"E:\New folder (5)\ConsoleApp1\tessdata-main"; // your tessdata folder

        try
        {
            using var pdf = PdfDocument.Load(pdfPath);
            using var ocr = new TesseractEngine(tessDataPath, "eng", EngineMode.Default);

            for (int i = 0; i < pdf.PageCount; i++)
            {
                using var bmp = pdf.Render(i, 300, 300, true);
                using var ms = new MemoryStream();
                bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                ms.Position = 0;

                using var pix = Pix.LoadFromMemory(ms.ToArray());
                using var page = ocr.Process(pix);

                Console.WriteLine($"\n--- Page {i + 1} ---");
                Console.WriteLine(page.GetText());
            }
             
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}
