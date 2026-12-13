namespace RAF_Projects.Models;

// Unit data produk toko komputer. Satu barang mewakili satu SKU;
// SerialNumbers berisi nomor seri unit fisik (jumlah = Stok).
public class Barang
{
    public string Kode { get; set; }
    public string Nama { get; set; }
    public KategoriBarang Kategori { get; set; }
    public string Spesifikasi { get; set; }
    public decimal Harga { get; set; }
    public int Stok { get; set; }
    public int GaransiBulan { get; set; }
    public List<string> SerialNumbers { get; set; } = new();
    public StatusStok StatusStok { get; set; }
    public string Deskripsi { get; set; }

    // Ambil dan "konsumsi" satu nomor seri pertama (dipakai penjualan otomatis).
    public string AmbilSerialPertama()
    {
        if (SerialNumbers.Count == 0) return string.Empty;
        string sn = SerialNumbers[0];
        SerialNumbers.RemoveAt(0);
        return sn;
    }

    // Ambil nomor seri spesifik dari daftar unit fisik.
    public bool AmbilSerialSpesifik(string serial)
    {
        int idx = SerialNumbers.IndexOf(serial);
        if (idx < 0) return false;
        SerialNumbers.RemoveAt(idx);
        return true;
    }
}
