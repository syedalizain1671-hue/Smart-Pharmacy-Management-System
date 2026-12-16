using SmartPharmacySystem.Forms;
using PdfSharp.Fonts;

namespace SmartPharmacySystem;

static class Program
{
    [STAThread]
    static void Main()
    {
        GlobalFontSettings.UseWindowsFontsUnderWindows = true;

        ApplicationConfiguration.Initialize();

        Application.Run(new SalesForm());
    }
}