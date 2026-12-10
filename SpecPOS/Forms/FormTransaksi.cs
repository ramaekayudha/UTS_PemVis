using SpecPOS.Helpers;
using SpecPOS.Models;

namespace SpecPOS.Forms;

// Form inti POS: katalog produk, keranjang, diskon, PPN, dan pembayaran.
public partial class FormTransaksi : Form
{
    // Riwayat penjualan in-memory, dibaca FormRiwayat (Kriteria 7).
    public static List<Transaksi> RiwayatTransaksi = new();

    private List<Barang> _daftarBarang = new();
    private List<TransaksiItem> _keranjang = new();
    private decimal _totalTerakhir = 0m;

    public event EventHandler TransaksiSelesai;

    public FormTransaksi()
    {
        InitializeComponent();
    }

    // Load: prepare combo kategori, konstanta diskon/PPN, dan grid produk.
    private void FormTransaksi_Load(object sender, EventArgs e)
    {
        picLogo.Image = DataManager.LoadAssetImage("logo_unsia.png");
        lblFooter.Text = DataManager.NAMA_TOKO + " v" + DataManager.VERSI + " | © 2026 Kelompok 8";

        _daftarBarang = DataManager.DaftarBarang;

        cmbFilterKat.Items.Clear();
        cmbFilterKat.Items.Add("Semua Kategori");
        foreach (string nama in Enum.GetNames(typeof(KategoriBarang))) cmbFilterKat.Items.Add(nama);
        cmbFilterKat.SelectedIndex = 0;

        numDiskon.Maximum = (decimal)(DataManager.DISKON_MAKS * 100);
        lblPpnTag.Text = "PPN " + ((int)(DataManager.PPN * 100)).ToString() + "%";

        tmrJam.Start();
        lblJam.Text = DateTime.Now.ToString("HH\\:mm\\:ss");
        MuatProduk();
        HitungTotal();
    }

    // Timer 1 detik: jam realtime pada header.
    private void tmrJam_Tick(object sender, EventArgs e)
    {
        lblJam.Text = DateTime.Now.ToString("HH\\:mm\\:ss");
    }

    // Muat ulang daftar produk dari master data (setelah CRUD atau transaksi).
    public void Segarkan()
    {
        _daftarBarang = DataManager.DaftarBarang;
        MuatProduk();
    }

    // Isi dgvProduk sesuai kata kunci dan filter kategori.
    private void MuatProduk()
    {
        dgvProduk.Rows.Clear();
        string kunci = txtCariProduk.Text.Trim();
        int idxKat = cmbFilterKat.SelectedIndex;

        foreach (Barang b in _daftarBarang)
        {
            if (idxKat > 0 && (int)b.Kategori != idxKat - 1) continue;
            if (kunci.Length > 0
                && b.Kode.IndexOf(kunci, StringComparison.OrdinalIgnoreCase) < 0
                && b.Nama.IndexOf(kunci, StringComparison.OrdinalIgnoreCase) < 0
                && b.Spesifikasi.IndexOf(kunci, StringComparison.OrdinalIgnoreCase) < 0) continue;

            int row = dgvProduk.Rows.Add(
                b.Kode, b.Nama, b.Spesifikasi,
                CurrencyHelper.ToRupiah(b.Harga), b.Stok.ToString());

            if (b.Stok <= 0)
            {
                dgvProduk.Rows[row].DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(255, 235, 238);
                dgvProduk.Rows[row].Cells[4].Value = "0 (habis)";
            }
            dgvProduk.Rows[row].Tag = b;
        }
    }

    // Hitung subtotal, diskon, PPN, dan total memakai operator aritmatika.
    private void HitungTotal()
    {
        decimal subtotal = 0m;
        foreach (TransaksiItem item in _keranjang) subtotal += item.Harga;

        decimal diskon = subtotal * numDiskon.Value / 100m;
        decimal pajak = subtotal * (decimal)DataManager.PPN;
        decimal total = subtotal - diskon + pajak;

        _totalTerakhir = total;
        lblSubtotal.Text = CurrencyHelper.ToRupiah(subtotal);
        lblPpn.Text = CurrencyHelper.ToRupiah(pajak);
        lblTotal.Text = CurrencyHelper.ToRupiah(total);
        lblKeranjang.Text = "Keranjang (" + _keranjang.Count.ToString() + " unit)";
    }

    // CellDoubleClick produk: residu satu unit fisik ke keranjang.
    private void dgvProduk_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        Barang b = dgvProduk.Rows[e.RowIndex].Tag as Barang;
        if (b == null) return;

        if (b.Stok <= 0 || b.SerialNumbers.Count == 0)
        {
            MessageBox.Show("Barang " + b.Nama + " sedang habis. Stok fisik tersisa "
                + b.Stok.ToString() + " unit.", "Stok habis",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (b.StatusStok == StatusStok.PreOrder)
        {
            DialogResult yakin = MessageBox.Show(
                b.Nama + " berstatus PreOrder. Unit belum ada di toko.\n"
                + "Tetap masukkan ke keranjang sebagai pesan?",
                "Barang pre-order", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (yakin != DialogResult.Yes) return;
        }

        string serial;
        if (b.SerialNumbers.Count > 1)
        {
            using FormPilihSerial pilih = new FormPilihSerial(b);
            if (pilih.ShowDialog(this) != DialogResult.OK) return;
            serial = pilih.SelectedSerial;
        }
        else
        {
            serial = b.SerialNumbers[0];
        }

        TambahKeKeranjang(b, serial);
    }

    // Tambah unit ke keranjang sekaligus menahan nomor serinya.
    private void TambahKeKeranjang(Barang b, string serial)
    {
        foreach (TransaksiItem ada in _keranjang)
        {
            if (string.Equals(ada.SerialNumber, serial, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Unit " + serial + " sudah ada di keranjang.",
                    "Unit ganda", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

        if (!b.AmbilSerialSpesifik(serial))
        {
            MessageBox.Show("Nomor seri " + serial + " tidak lagi tersedia.",
                "Stok berubah", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            MuatProduk();
            return;
        }

        b.Stok = b.Stok - 1;
        decimal hargaSatuan = b.Harga;
        DateTime garansiAkhir = DateTime.Now.AddMonths(b.GaransiBulan);

        TransaksiItem item = new()
        {
            Barang = b,
            SerialNumber = serial,
            Harga = hargaSatuan,
            TanggalGaransiAkhir = garansiAkhir
        };
        _keranjang.Add(item);

        MuatKeranjang();
        MuatProduk();
    }

    // Isi dgvKeranjang dari daftar item yang ditahan.
    private void MuatKeranjang()
    {
        dgvKeranjang.Rows.Clear();

        int nomor = 1;
        foreach (TransaksiItem item in _keranjang)
        {
            int row = dgvKeranjang.Rows.Add(
                nomor.ToString(), item.Barang.Kode, item.Barang.Nama, item.Barang.Spesifikasi,
                item.SerialNumber, CurrencyHelper.ToRupiah(item.Harga),
                item.TanggalGaransiAkhir.ToString("dd-MM-yyyy"));
            dgvKeranjang.Rows[row].Tag = item;
            nomor++;
        }

        btnHapusItem.Enabled = dgvKeranjang.Rows.Count > 0;
        HitungTotal();
    }

    // CellClick keranjang: aktifkan tombol hapus item.
    private void dgvKeranjang_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        btnHapusItem.Enabled = e.RowIndex >= 0;
    }

    // Hapus Item: keluarkan unit terpilih dan kembalikan stok fisiknya.
    private void btnHapusItem_Click(object sender, EventArgs e)
    {
        if (dgvKeranjang.CurrentRow == null) return;

        TransaksiItem item = dgvKeranjang.CurrentRow.Tag as TransaksiItem;
        if (item == null) return;

        _keranjang.Remove(item);
        KembalikanUnit(item);
        MuatKeranjang();
        MuatProduk();
    }

    // Kembalikan satu unit fisik ke katalog (stok dan nomor seri).
    private void KembalikanUnit(TransaksiItem item)
    {
        Barang b = DataManager.CariBarang(item.Barang.Kode);
        if (b == null) return;

        if (!b.SerialNumbers.Contains(item.SerialNumber))
        {
            b.SerialNumbers.Add(item.SerialNumber);
            b.SerialNumbers.Sort();
        }
        b.Stok = b.Stok + 1;
    }

    // Bayar: buka dialog pembayaran lalu simpan transaksi dan struk.
    private void btnBayar_Click(object sender, EventArgs e)
    {
        if (_keranjang.Count == 0)
        {
            MessageBox.Show("Keranjang masih kosong. Klik ganda produk untuk menambah unit.",
                "Keranjang kosong", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        decimal subtotal = 0m;
        foreach (TransaksiItem item in _keranjang) subtotal += item.Harga;

        decimal diskon = subtotal * numDiskon.Value / 100m;
        decimal pajak = subtotal * (decimal)DataManager.PPN;
        decimal total = subtotal - diskon + pajak;

        using FormPembayaran dlg = new FormPembayaran(total);
        if (dlg.ShowDialog(this) != DialogResult.OK)
        {
            MessageBox.Show("Pembayaran dibatalkan. Keranjang tetap tersimpan.",
                "Dibatalkan", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        Transaksi t = new()
        {
            NoTransaksi = DataManager.GenerateNoTransaksi(),
            Tanggal = DateTime.Now,
            Items = new List<TransaksiItem>(_keranjang),
            Subtotal = subtotal,
            Diskon = diskon,
            Pajak = pajak,
            Total = total,
            Bayar = dlg.JumlahBayar,
            Kembalian = dlg.Kembalian,
            Metode = dlg.Metode,
            Status = StatusTransaksi.Sukses,
            Catatan = dlg.Catatan
        };

        FormTransaksi.RiwayatTransaksi.Add(t);
        SimpanJson();

        if (chkCetak.Checked)
        {
            using FormStruk struk = new FormStruk(t);
            struk.ShowDialog(this);
        }

        KosongkanKeranjang(false);
        TransaksiSelesai?.Invoke(this, EventArgs.Empty);

        MessageBox.Show("Transaksi " + t.NoTransaksi + " berhasil.\n"
            + "Total: " + CurrencyHelper.ToRupiah(t.Total) + "\n"
            + "Bayar: " + CurrencyHelper.ToRupiah(t.Bayar) + "\n"
            + "Kembalian: " + CurrencyHelper.ToRupiah(t.Kembalian) + "\n"
            + "Metode: " + t.Metode,
            "Transaksi sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // Reset: buang seluruh unit di keranjang dan kembalikan ke stok.
    private void btnReset_Click(object sender, EventArgs e)
    {
        if (_keranjang.Count == 0)
        {
            MessageBox.Show("Keranjang sudah kosong.", "Reset keranjang",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        DialogResult yakin = MessageBox.Show(
            "Kosongkan keranjang " + _keranjang.Count.ToString()
            + " unit dan kembalikan stoknya?",
            "Konfirmasi reset", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (yakin != DialogResult.Yes) return;

        KosongkanKeranjang(true);
    }

    // Bersihkan keranjang; opsional mengembalikan unit ke stok katalog.
    private void KosongkanKeranjang(bool kembalikanStok)
    {
        if (kembalikanStok)
        {
            foreach (TransaksiItem item in _keranjang) KembalikanUnit(item);
        }

        _keranjang.Clear();
        numDiskon.Value = 0m;
        MuatKeranjang();
        MuatProduk();
    }

    // Reset dari menu Transaksi > Baru.
    public void ResetTransaksi()
    {
        KosongkanKeranjang(true);
        txtCariProduk.Clear();
        cmbFilterKat.SelectedIndex = 0;
        rdoTunai.Checked = true;
    }

    // Tulis stok terbaru ke file JSON katalog.
    private void SimpanJson()
    {
        try
        {
            DataManager.SaveBarang(DataManager.GetDataBarangPath(), _daftarBarang);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Transaksi tersimpan di memori, tetapi gagal menulis file katalog:\n"
                + ex.Message, "Gagal menyimpan file", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // VChanged diskon: total dihitung ulang seketika.
    private void numDiskon_ValueChanged(object sender, EventArgs e)
    {
        HitungTotal();
    }

    // CheckedChanged salah satu RadioButton metode.
    private void rdoMetode_CheckedChanged(object sender, EventArgs e)
    {
        RadioButton rb = sender as RadioButton;
        if (rb == null || !rb.Checked) return;
        grpBayar.Text = "Ringkasan Pembayaran — " + rb.Text;
    }

    // SelectedIndexChanged filter kategori produk.
    private void cmbFilterKat_SelectedIndexChanged(object sender, EventArgs e)
    {
        MuatProduk();
    }

    // Cari Produk: jalankan filter manual dari tombol.
    private void btnCariProduk_Click(object sender, EventArgs e)
    {
        MuatProduk();
        if (dgvProduk.Rows.Count == 0)
        {
            MessageBox.Show("Tidak ada produk yang cocok dengan filter saat ini.",
                "Hasil kosong", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    // Enter pada kolom cari produk.
    private void txtCariProduk_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            btnCariProduk_Click(sender, e);
        }
    }

    // CheckBox struk: mengubah label tombol bayar.
    private void chkCetak_CheckedChanged(object sender, EventArgs e)
    {
        btnBayar.Text = chkCetak.Checked ? "BAYAR" : "BAYAR (tanpa struk)";
    }

    // Jumlah transaksi sukses pada tanggal tertentu (dipakai dashboard).
    public static int HitungTransaksi(DateTime hari)
    {
        int jumlah = 0;
        foreach (Transaksi t in RiwayatTransaksi)
        {
            if (t.Status == StatusTransaksi.Sukses && t.Tanggal.Date == hari.Date) jumlah++;
        }
        return jumlah;
    }

    // Omzet transaksi sukses pada tanggal tertentu.
    public static decimal TotalOmzet(DateTime hari)
    {
        decimal omzet = 0m;
        foreach (Transaksi t in RiwayatTransaksi)
        {
            if (t.Status == StatusTransaksi.Sukses && t.Tanggal.Date == hari.Date) omzet += t.Total;
        }
        return omzet;
    }
}
