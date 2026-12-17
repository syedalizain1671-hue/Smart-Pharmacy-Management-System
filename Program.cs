using SmartPharmacySystem.Forms;
<<<<<<< HEAD
=======
using PdfSharp.Fonts;

>>>>>>> b895213ad00ce5d32b4180079b19d260ea48f3fb
namespace SmartPharmacySystem;

static class Program
{
    [STAThread]
    static void Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new LoginForm());
    }
}