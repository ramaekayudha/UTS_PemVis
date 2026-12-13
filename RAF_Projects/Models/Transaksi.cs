namespace RAF_Projects.Models;

// Header transaksi penjualan lengkap beserta rincian perhitungannya.
public class Transaksi
{
    public string NoTransaksi { get; set; }
    public DateTime Tanggal { get; set; }
    public List<TransaksiItem> Items { get; set; } = new();
    public decimal Subtotal { get; set; }
    public decimal Diskon { get; set; }
    public decimal Pajak { get; set; }
    public decimal Total { get; set; }
    public decimal Bayar { get; set; }
    public decimal Kembalian { get; set; }
    public MetodePembayaran Metode { get; set; }
    public StatusTransaksi Status { get; set; }
    public string Catatan { get; set; }
}
