using System;
using System.IO;
using GroupDocs.Conversion.Options.Convert;
using GroupDocs.Conversion.Options.Load;

namespace GroupDocs.Conversion.Examples.CSharp.AdvancedUsage
{
    /// <summary>
    /// This example demonstrates how to supply a password only when a document turns out to need one:
    /// the load options delegate is asked once more after a failed load, with the failed options in
    /// LoadContext.FailedLoadOptions.
    /// </summary>
    internal static class LoadPasswordProtectedDocumentWhenNeeded
    {
        public static void Run()
        {
            string outputFolder = Constants.GetOutputDirectoryPath();
            string outputFile = Path.Combine(outputFolder, "converted.pdf");

            Func<LoadContext, LoadOptions> getLoadOptions = loadContext =>
            {
                IPasswordLoadOptions failedOptions = loadContext.FailedLoadOptions as IPasswordLoadOptions;
                if (loadContext.Attempt < 2 || failedOptions == null)
                {
                    return null;
                }

                failedOptions.Password = "12345";
                return (LoadOptions)failedOptions;
            };

            using (Converter converter = new Converter(Constants.SAMPLE_DOCX_WITH_PASSWORD, getLoadOptions))
            {
                PdfConvertOptions options = new PdfConvertOptions();
                converter.Convert(outputFile, options);
            }

            Console.WriteLine("\nPassword-protected document converted with the password supplied on demand. \nCheck output in {0}", outputFolder);
        }
    }
}
