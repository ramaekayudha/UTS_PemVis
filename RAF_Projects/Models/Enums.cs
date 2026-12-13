namespace RAF_Projects.Models;

// Kriteria UTS 10: Enum. Dipakai untuk kategori produk, metode bayar,
// status transaksi, status garansi, dan status stok.
public enum KategoriBarang
{
    Laptop,
    Desktop,
    Processor,
    Motherboard,
    VGA,
    RAM,
    Storage,
    PSU,
    Casing,
    Monitor,
    Peripheral,
    Aksesoris,
    Lainnya
}

public enum MetodePembayaran
{
    Tunai,
    Transfer,
    QRIS,
    KartuDebit,
    KartuKredit
}

public enum StatusTransaksi
{
    Sukses,
    Batal,
    Pending
}

public enum StatusGaransi
{
    Aktif,
    Kadaluarsa,
    Void
}

public enum StatusStok
{
    Tersedia,
    Menipis,
    Habis,
    PreOrder
}
