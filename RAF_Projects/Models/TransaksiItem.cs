namespace RAF_Projects.Models;

// Baris keranjang penjualan: satu unit fisik = satu nomor seri.
public class TransaksiItem
{
    public Barang Barang { get; set; }
    public string SerialNumber { get; set; }
    public decimal Harga { get; set; }
    public DateTime TanggalGaransiAkhir { get; set; }

    // Status garansi dihitung terhadap tanggal transaksi (Kriteria 9 & 10).
    public StatusGaransi HitungStatusGaransi(DateTime tanggalTransaksi)
    {
        if (string.IsNullOrEmpty(SerialNumber)) return StatusGaransi.Void;
        return tanggalTransaksi <= TanggalGaransiAkhir
            ? StatusGaransi.Aktif
            : StatusGaransi.Kadaluarsa;
    }
}
