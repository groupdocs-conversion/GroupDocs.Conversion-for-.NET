using System;
using System.IO;
using GroupDocs.Conversion.Options.Convert;

namespace GroupDocs.Conversion.Examples.CSharp.AdvancedUsage
{
    /// <summary>
    /// This example demonstrates how to convert a document to DocLang, an XML description of a document
    /// made for language models, as a DCLX archive with a picture of every page.
    /// </summary>
    internal static class ConvertToDocLang
    {
        public static void Run()
        {
            string outputFolder = Constants.GetOutputDirectoryPath();
            string outputFile = Path.Combine(outputFolder, "converted.dclx");

            using (Converter converter = new Converter(Constants.SAMPLE_PDF))
            {
                DocLangConvertOptions options = new DocLangConvertOptions
                {
                    IncludePageImages = true
                };
                converter.Convert(outputFile, options);
            }

            Console.WriteLine("\nConversion to DocLang completed successfully. \nCheck output in {0}", outputFolder);
        }
    }
}
