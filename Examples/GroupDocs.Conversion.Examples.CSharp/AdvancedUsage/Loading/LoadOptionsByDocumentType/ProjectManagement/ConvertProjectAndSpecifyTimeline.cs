using System;
using System.IO;
using GroupDocs.Conversion.Contracts;
using GroupDocs.Conversion.Options.Convert;
using GroupDocs.Conversion.Options.Load;

namespace GroupDocs.Conversion.Examples.CSharp.AdvancedUsage
{
    /// <summary>
    /// This example demonstrates how to convert a project document to pdf and set the date range and the timescale of the Gantt chart
    /// </summary>
    internal static class ConvertProjectAndSpecifyTimeline
    {
        public static void Run()
        {
            string outputFolder = Constants.GetOutputDirectoryPath();
            string outputFile = Path.Combine(outputFolder, "converted.pdf");

            Func<LoadContext, LoadOptions> getLoadOptions = loadContext => new ProjectManagementLoadOptions
            {
                StartDate = new DateTime(2000, 6, 1),
                EndDate = new DateTime(2000, 9, 30),
                Timescale = ProjectManagementTimescale.Months
            };

            using (Converter converter = new Converter(Constants.SAMPLE_MPP, getLoadOptions))
            {
                PdfConvertOptions options = new PdfConvertOptions();
                converter.Convert(outputFile, options);
            }

            Console.WriteLine("\nProject document converted successfully. \nCheck output in {0}", outputFolder);
        }
    }
}
