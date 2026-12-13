using RAF_Projects.Helpers;
using RAF_Projects.Models;

namespace RAF_Projects.Forms;

// Riwayat penjualan diambil dari daftar in-memory UcTransaksi (Kriteria 7).
public partial class UcRiwayat : UserControl
{
    public UcRiwayat()
    {
        InitializeComponent();
        DoubleBuffered = true;
    }

    // Load: set rentang tanggal default (mulai awal bulan) lalu isi grid.
    private void UcRiwayat_Load(object sender, EventArgs e)
    {
        ThemeHelper.Warnai(this);

        // Area kosong di bawah tabel disamakan dengan warna halaman dan bingkai
        // dilepas, sehingga tidak terlihat sebagai blok putih raksasa.
        dgvRiwayat.BackgroundColor = BackColor;
        dgvRiwayat.BorderStyle = BorderStyle.None;

        lblFooter.Text = DataManager.NAMA_TOKO + " v" + DataManager.VERSI + " | © 2026 Kelompok 8";

        dtpDari.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
        dtpSampai.Value = DateTime.Now;
        MuatRiwayat();
    }

    // Muat ulang grid dari daftar transaksi (dipanggil FormMain).
    public void Segarkan()
    {
        MuatRiwayat();
    }

    // Dipanggil FormMain untuk laporan harian/bulanan.
    public void TerapkanRentang(DateTime dari, DateTime sampai)
    {
        dtpDari.Value = dari;
        dtpSampai.Value = sampai;
        MuatRiwayat();
    }

    // Bangun ulang baris grid sesuai filter tanggal dan status.
    private void MuatRiwayat()
    {
        dgvRiwayat.Rows.Clear();

        DateTime awal = dtpDari.Value.Date;
        DateTime akhir = dtpSampai.Value.Date.AddDays(1).AddMilliseconds(-1);
        decimal omzet = 0m;
        int unit = 0;

        foreach (Transaksi t in UcTransaksi.RiwayatTransaksi)
        {
            if (t.Tanggal < awal || t.Tanggal > akhir) continue;
            if (chkSukses.Checked && t.Status != StatusTransaksi.Sukses) continue;

            int idx = dgvRiwayat.Rows.Add(
                t.NoTransaksi,
                t.Tanggal.ToString("dd-MM-yyyy HH\\:mm\\:ss"),
                t.Items.Count.ToString(),
                CurrencyHelper.ToRupiah(t.Total),
                t.Metode.ToString(),
                t.Status.ToString());
            dgvRiwayat.Rows[idx].Tag = t;

            if (t.Status == StatusTransaksi.Sukses)
            {
                omzet += t.Total;
                unit += t.Items.Count;
            }
        }

        lblRingkasan.Text = "Menampilkan " + dgvRiwayat.Rows.Count.ToString()
            + " transaksi | Unit terjual: " + unit.ToString()
            + " | Omzet: " + CurrencyHelper.ToRupiah(omzet);
    }

    // Ambil objek transaksi dari baris terpilih.
    private Transaksi TransaksiTerpilih()
    {
        if (dgvRiwayat.CurrentRow == null) return null;
        return dgvRiwayat.CurrentRow.Tag as Transaksi;
    }

    // Filter: tolak rentang tanggal yang terbalik.
    private void btnFilter_Click(object sender, EventArgs e)
    {
        if (dtpDari.Value.Date > dtpSampai.Value.Date)
        {
            MessageBox.Show("Tanggal awal tidak boleh lebih besar dari tanggal akhir.",
                "Rentang tanggal salah", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        MuatRiwayat();
    }

    // Refresh: muat ulang seluruh transaksi tanpa menutup dialog lain.
    private void btnRefresh_Click(object sender, EventArgs e)
    {
        MuatRiwayat();
        MessageBox.Show("Data riwayat dimuat ulang (" + UcTransaksi.RiwayatTransaksi.Count
            + " transaksi tersimpan di memori aplikasi).",
            "Refresh", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // CheckBox filter status: grid langsung disaring ulang.
    private void chkSukses_CheckedChanged(object sender, EventArgs e)
    {
        MuatRiwayat();
    }

    // DateTimePicker awal berubah: sinkronkan bila melewati tanggal akhir.
    private void dtpDari_ValueChanged(object sender, EventArgs e)
    {
        if (dtpDari.Value.Date > dtpSampai.Value.Date) dtpSampai.Value = dtpDari.Value;
        MuatRiwayat();
    }

    // DateTimePicker akhir berubah: sinkronkan bila mendahului tanggal awal.
    private void dtpSampai_ValueChanged(object sender, EventArgs e)
    {
        if (dtpSampai.Value.Date < dtpDari.Value.Date) dtpDari.Value = dtpSampai.Value;
        MuatRiwayat();
    }

    // CellDoubleClick: sama seperti menu Lihat Struk.
    private void dgvRiwayat_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        dgvRiwayat.CurrentCell = dgvRiwayat.Rows[e.RowIndex].Cells[0];
        BukaStruk();
    }

    // ContextMenuStrip: lihat struk transaksi terpilih.
    private void mnuLihatStruk_Click(object sender, EventArgs e)
    {
        BukaStruk();
    }

    // Tampilkan dialog struk untuk transaksi terpilih.
    private void BukaStruk()
    {
        Transaksi t = TransaksiTerpilih();
        if (t == null)
        {
            MessageBox.Show("Pilih terlebih dahulu transaksi yang ingin dilihat struknya.",
                "Belum ada pilihan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using FormStruk struk = new FormStruk(t);
        struk.ShowDialog(this);
    }

    // ContextMenuStrip: salin nomor transaksi ke clipboard.
    private void mnuSalinNomor_Click(object sender, EventArgs e)
    {
        Transaksi t = TransaksiTerpilih();
        if (t == null) return;

        try
        {
            Clipboard.SetText(t.NoTransaksi);
            MessageBox.Show("Nomor transaksi " + t.NoTransaksi + " disalin ke clipboard.",
                "Salin nomor", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Gagal menyalin: " + ex.Message,
                "Salin nomor", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
