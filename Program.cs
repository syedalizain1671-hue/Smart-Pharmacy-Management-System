using SmartPharmacySystem.Forms;
using PdfSharp.Fonts;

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
        // string connectionString = "Server=localhost;Database=SmartPharmacyDB;Trusted_Connection=True;TrustServerCertificate=True;";
        Application.Run(new LoginForm());
    }
}