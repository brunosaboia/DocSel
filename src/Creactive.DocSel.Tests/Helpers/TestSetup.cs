using System.Runtime.CompilerServices;
using PdfSharp.Fonts;
using PdfSharp.Snippets.Font;

namespace Creactive.DocSel.Tests.Helpers
{
    /// <summary>
    /// Assembly-wide test setup. PDFsharp needs a font resolver to (re)generate AcroForm
    /// field appearances; on headless / non-Windows machines no system fonts are available,
    /// so we install PDFsharp's bundled FailsafeFontResolver exactly once for the whole run.
    /// </summary>
    internal static class TestSetup
    {
        [ModuleInitializer]
        public static void Initialize()
        {
            if (GlobalFontSettings.FontResolver is null)
            {
                GlobalFontSettings.FontResolver = new FailsafeFontResolver();
            }
        }
    }
}
