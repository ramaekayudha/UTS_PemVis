using System.Globalization;
using RAF_Projects.Models;

namespace RAF_Projects.Helpers;

// Validasi input form: kolom wajib, angka, dan keunikan kode barang.
public static class Validator
{
    // Mengembalikan true bila masih ada TextBox yang kosong (input belum lengkap).
    public static bool IsEmpty(params TextBox[] textBoxes)
    {
        foreach (TextBox tb in textBoxes)
        {
            if (tb == null || string.IsNullOrWhiteSpace(tb.Text)) return true;
        }
        return false;
    }

    // Cek apakah teks berupa angka (mendukung pemisah ribuan format id-ID).
    public static bool IsNumeric(string s)
    {
        if (string.IsNullOrWhiteSpace(s)) return false;
        return decimal.TryParse(s.Trim(), NumberStyles.Number,
            CultureInfo.GetCultureInfo("id-ID"), out _);
    }

    // Kode barang harus unik. excludeKode dipakai saat mode edit.
    public static bool IsUniqueKode(List<Barang> list, string kode, string excludeKode = null)
    {
        foreach (Barang b in list)
        {
            if (excludeKode != null &&
                string.Equals(b.Kode, excludeKode, StringComparison.OrdinalIgnoreCase))
                continue;

            if (string.Equals(b.Kode, kode, StringComparison.OrdinalIgnoreCase)) return false;
        }
        return true;
    }

    // Nomor seri tidak boleh sama dengan nomor seri barang lain.
    public static bool IsUniqueSerial(List<Barang> list, string serial, string kodeSendiri)
    {
        foreach (Barang b in list)
        {
            if (string.Equals(b.Kode, kodeSendiri, StringComparison.OrdinalIgnoreCase)) continue;
            foreach (string sn in b.SerialNumbers)
            {
                if (string.Equals(sn, serial, StringComparison.OrdinalIgnoreCase)) return false;
            }
        }
        return true;
    }
}
