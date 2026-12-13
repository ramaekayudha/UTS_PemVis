using System.Globalization;

namespace RAF_Projects.Helpers;

// Format mata uang Rupiah untuk label, struk, dan DataGridView.
public static class CurrencyHelper
{
    // Contoh hasil: Rp 18.500.000
    public static string ToRupiah(decimal nilai)
    {
        return "Rp " + nilai.ToString("N0", CultureInfo.GetCultureInfo("id-ID"));
    }

    // Versi long untuk kolom DataGridView (tanpa prefiks agar ringkas).
    public static string ToAngka(decimal nilai)
    {
        return nilai.ToString("N0", CultureInfo.GetCultureInfo("id-ID"));
    }
}
