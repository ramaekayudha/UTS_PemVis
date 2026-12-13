using System.Text.Json;
using System.Text.Json.Serialization;

namespace RAF_Projects.Models;

// Pusat penyimpanan data: baca/tulis JSON, nomor transaksi, dan aset gambar.
// Kriteria 8: konstanta aplikasi didefinisikan di sini agar dipakai semua form.
public static class DataManager
{
    // ----- Konstanta (Kriteria 8) -----
    public const double PPN = 0.11;
    public const double DISKON_MAKS = 0.25;
    public const string NAMA_TOKO = "RAF Projects";
    public const string TAGLINE = "Point of Sale Spesialis Komputer & Spesifikasi";
    public const string VERSI = "1.0.0";
    public const string ALAMAT_TOKO = "Jl. Raya Toko Komputer No. 88, Jakarta";

    // Master data barang, diisi FormMain_Load dan dipakai seluruh form.
    public static List<Barang> DaftarBarang = new();

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Converters = { new JsonStringEnumConverter() }
    };

    // Bentuk root file JSON: { "barang": [ ... ] }
    private class BarangRoot
    {
        public List<Barang> Barang { get; set; } = new();
    }

    // Lokasi file database JSON relatif terhadap folder eksekusi aplikasi.
    public static string GetDataBarangPath()
    {
        return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "data_barang.json");
    }

    // Lokasi aset (logo) di folder Assets pada output build.
    public static string GetAssetPath(string namaFile)
    {
        return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", namaFile);
    }

    // Muat gambar aset, kembalikan null bila file tidak ditemukan.
    public static Image LoadAssetImage(string namaFile)
    {
        try
        {
            string path = GetAssetPath(namaFile);
            if (!File.Exists(path)) return null;
            return Image.FromFile(path);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Gagal memuat aset " + namaFile + ": " + ex.Message);
            return null;
        }
    }

    // Baca daftar barang dari file JSON.
    public static List<Barang> LoadBarang(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException("File data barang tidak ditemukan.", path);

        string teks = File.ReadAllText(path);
        BarangRoot root = JsonSerializer.Deserialize<BarangRoot>(teks, JsonOptions);

        List<Barang> hasil = root?.Barang ?? new List<Barang>();
        foreach (Barang b in hasil)
        {
            b.SerialNumbers ??= new List<string>();
        }
        return hasil;
    }

    // Simpan daftar barang ke file JSON dengan format rapi.
    // Penulisan dilakukan secara atomik: katalog ditulis ke file sementara lalu
    // ditukar dengan file asli, sehingga katalog tidak pernah tersusun setengah
    // jadi saat aplikasi ditutup mendadak ataulistrik padam.
    public static void SaveBarang(string path, List<Barang> data)
    {
        BarangRoot root = new() { Barang = data };
        string teks = JsonSerializer.Serialize(root, JsonOptions);

        string folder = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(folder) && !Directory.Exists(folder))
            Directory.CreateDirectory(folder);

        string sementara = path + ".tmp";
        string cadangan = path + ".bak";

        File.WriteAllText(sementara, teks);

        if (!File.Exists(path))
        {
            File.Move(sementara, path);
            return;
        }

        try
        {
            // File.Replace menukar file secara atomik dan menyimpan salinan aslinya.
            File.Replace(sementara, path, cadangan, true);
        }
        catch (PlatformNotSupportedException)
        {
            // Filesystem tanpa dukungan Replace (mis. FAT32): salin cadangan lalu timpa.
            File.Copy(path, cadangan, true);
            File.Move(sementara, path, true);
        }
    }

    // Nomor transaksi unik: TRX-yyyyMMdd-HHmmss-XXX
    public static string GenerateNoTransaksi()
    {
        Random rnd = new();
        return "TRX-" + DateTime.Now.ToString("yyyyMMdd") + "-"
             + DateTime.Now.ToString("HHmmss") + "-"
             + rnd.Next(100, 1000).ToString();
    }

    // Cari barang berdasarkan kode, null bila tidak ada.
    public static Barang CariBarang(string kode)
    {
        foreach (Barang b in DaftarBarang)
        {
            if (string.Equals(b.Kode, kode, StringComparison.OrdinalIgnoreCase)) return b;
        }
        return null;
    }
}
