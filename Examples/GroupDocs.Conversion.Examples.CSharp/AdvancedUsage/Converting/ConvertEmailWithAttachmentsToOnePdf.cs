using System;
using System.IO;
using GroupDocs.Conversion.Options.Convert;
using GroupDocs.Conversion.Options.Load;

namespace GroupDocs.Conversion.Examples.CSharp.AdvancedUsage
{
    /// <summary>
    /// This example demonstrates how to convert an email and its attachments into one PDF
    /// with a bookmark for each part.
    /// </summary>
    internal static class ConvertEmailWithAttachmentsToOnePdf
    {
        public static void Run()
        {
            string outputFolder = Constants.GetOutputDirectoryPath();
            string outputFile = Path.Combine(outputFolder, "converted.pdf");

            Func<LoadContext, LoadOptions> getLoadOptions = loadContext =>
                loadContext.HierarchyLevel == 0 ? new EmailLoadOptions { MergeAttachments = true } : null;

            using (Converter converter = new Converter(Constants.SAMPLE_EML_WITH_ATTACHMENT, getLoadOptions))
            {
                PdfConvertOptions options = new PdfConvertOptions();
                converter.Convert(outputFile, options);
            }

            Console.WriteLine("\nEmail and its attachments converted into one PDF. \nCheck output in {0}", outputFolder);
        }
    }
}
