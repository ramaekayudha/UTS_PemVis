using System.Globalization;
using RAF_Projects.Forms;

namespace RAF_Projects;

internal static class Program
{
    // Entry point aplikasi: selalu mulai dari FormSplash.
    [STAThread]
    private static void Main()
    {
        BudayaIndonesia();
        ApplicationConfiguration.Initialize();
        Application.Run(new FormSplash());
    }

    // Pakai budaya id-ID supaya tanggal dan angka konsisten gaya Indonesia.
    private static void BudayaIndonesia()
    {
        CultureInfo budaya = CultureInfo.GetCultureInfo("id-ID");
        CultureInfo.DefaultThreadCurrentCulture = budaya;
        CultureInfo.DefaultThreadCurrentUICulture = budaya;
        Thread.CurrentThread.CurrentCulture = budaya;
        Thread.CurrentThread.CurrentUICulture = budaya;
    }
}
