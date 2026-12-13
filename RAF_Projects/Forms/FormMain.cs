using System.Globalization;
using RAF_Projects.Helpers;
using RAF_Projects.Models;

namespace RAF_Projects.Forms;

// Cangkang utama: MenuStrip, Sidebar, Header, dan Content Panel (Kriteria 2, 3, 4, 7, 9).
public partial class FormMain : Form
{
    private static readonly CultureInfo CULTURE_ID = CultureInfo.GetCultureInfo("id-ID");

    private UcDashboard _ucDashboard;
    private UcTransaksi _ucTransaksi;
    private UcMasterBarang _ucMaster;
    private UcRiwayat _ucRiwayat;

    private UserControl _viewAktif;
    private bool _bolehTutup = false;

    public FormMain()
    {
        InitializeComponent();
        DoubleBuffered = true;
        Text = DataManager.NAMA_TOKO + " - " + DataManager.TAGLINE;
    }

    // Load: tema shell, muat master data, pasang view, lalu aktifkan jam.
    private void FormMain_Load(object sender, EventArgs e)
    {
        ThemeHelper.PasangIkon(this);
        ThemeHelper.PasangSidebar(pnlSidebar, picSidebar, lblBrand,
            btnNavDashboard, btnNavTransaksi, btnNavMaster, btnNavRiwayat);
        ThemeHelper.PasangHeaderPutih(lblFormTitle, lblJam, picUnsia, lblInstitusi);
        ThemeHelper.Warnai(this);

        lblStatusVersi.Text = "RAF Projects v" + DataManager.VERSI + " | © 2026 Kelompok 8";
        lblStatusUser.Text = "User: Admin";

        if (!MuatData()) return;

        UcTransaksi.SeedDataRiwayat();

        PasangView();

        Navigasi(btnNavDashboard, _ucDashboard, "Dashboard");
        tmrJam.Start();
        PerbaruiJam();
    }

    // Baca Assets\data_barang.json; tampilkan MessageBox Error dan tutup bila gagal.
    private bool MuatData()
    {
        string path = DataManager.GetDataBarangPath();

        if (!File.Exists(path))
        {
            _bolehTutup = true;
            MessageBox.Show("Berkas data barang tidak ditemukan di:" + Environment.NewLine + path
                + Environment.NewLine + Environment.NewLine + "Aplikasi akan ditutup.",
                "Data tidak ditemukan", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Close();
            return false;
        }

        try
        {
            DataManager.DaftarBarang = DataManager.LoadBarang(path);
        }
        catch (Exception ex)
        {
            _bolehTutup = true;
            MessageBox.Show("Gagal membaca data barang:" + Environment.NewLine + ex.Message,
                "Kesalahan format JSON", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Close();
            return false;
        }

        if (DataManager.DaftarBarang.Count == 0)
        {
            MessageBox.Show("Berkas data terbaca, tetapi tidak ada barang di dalamnya.",
                "Katalog kosong", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        return true;
    }

    // Siapkan empat view sekali saja supaya status kerja (keranjang, isian) tidak hilang.
    private void PasangView()
    {
        _ucDashboard = new UcDashboard();
        _ucTransaksi = new UcTransaksi();
        _ucMaster = new UcMasterBarang();
        _ucRiwayat = new UcRiwayat();

        _ucMaster.DataBerubah += FormAnak_DataBerubah;
        _ucTransaksi.TransaksiSelesai += FormTransaksi_TransaksiSelesai;
    }

    // Tampilkan satu UserControl ke Content Panel dan perbarui judul header.
    public void ShowView(UserControl view, string title)
    {
        if (view == null) return;

        // Lepas dahulu agar Controls.Clear() tidak ikut membuang view yang masih dipakai.
        if (_viewAktif != null) pnlContent.Controls.Remove(_viewAktif);

        pnlContent.Controls.Clear();
        view.Dock = DockStyle.Fill;
        pnlContent.Controls.Add(view);
        _viewAktif = view;

        lblFormTitle.Text = title;
    }

    // Navigasi sidebar/menu: tandai tombol aktif, buka view, segarkan isinya.
    private void Navigasi(Button nav, UserControl view, string judul)
    {
        ThemeHelper.SetNavAktif(nav,
            btnNavDashboard, btnNavTransaksi, btnNavMaster, btnNavRiwayat);
        ShowView(view, judul);

        if (view == _ucDashboard) _ucDashboard.MuatDashboard();
        if (view == _ucRiwayat) _ucRiwayat.Segarkan();

        lblStatusSiap.Text = "Aktif: " + judul;
    }

    // Master barang berubah: segarkan katalog transaksi dan dashboard.
    private void FormAnak_DataBerubah(object sender, EventArgs e)
    {
        _ucTransaksi?.Segarkan();
        _ucDashboard?.MuatDashboard();
        lblStatusSiap.Text = "Katalog diperbarui: " + DataManager.DaftarBarang.Count + " SKU";
    }

    // Transaksi selesai: segarkan master, riwayat, dan dashboard.
    private void FormTransaksi_TransaksiSelesai(object sender, EventArgs e)
    {
        _ucMaster?.Segarkan();
        _ucRiwayat?.Segarkan();
        _ucDashboard?.MuatDashboard();
        lblStatusSiap.Text = "Transaksi tersimpan — "
            + UcTransaksi.RiwayatTransaksi.Count + " nota tercatat";
    }

    // Timer 1 detik: jam realtime format Indonesia di header.
    private void tmrJam_Tick(object sender, EventArgs e)
    {
        PerbaruiJam();
    }

    private void PerbaruiJam()
    {
        lblJam.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy HH\\:mm\\:ss", CULTURE_ID);
    }

    private void btnNavDashboard_Click(object sender, EventArgs e)
    {
        Navigasi(btnNavDashboard, _ucDashboard, "Dashboard");
    }

    private void btnNavTransaksi_Click(object sender, EventArgs e)
    {
        Navigasi(btnNavTransaksi, _ucTransaksi, "Transaksi");
    }

    private void btnNavMaster_Click(object sender, EventArgs e)
    {
        Navigasi(btnNavMaster, _ucMaster, "Master Barang");
    }

    private void btnNavRiwayat_Click(object sender, EventArgs e)
    {
        Navigasi(btnNavRiwayat, _ucRiwayat, "Riwayat");
    }

    // Menu File > Logout: akhiri sesi Admin dan kosongkan transaksi berjalan.
    private void mnuLogout_Click(object sender, EventArgs e)
    {
        DialogResult jawab = MessageBox.Show(
            "Akhiri sesi Admin dan kosongkan transaksi berjalan?",
            "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (jawab == DialogResult.No) return;

        _ucTransaksi?.ResetTransaksi();
        Navigasi(btnNavDashboard, _ucDashboard, "Dashboard");
        lblStatusUser.Text = "User: -";
        lblStatusSiap.Text = "Sesi Admin diakhiri";
        _ucDashboard?.MuatDashboard();
        MessageBox.Show("Sesi Admin telah diakhiri.", "Logout",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // Menu File > Keluar: tutup aplikasi lewat FormClosing.
    private void mnuKeluar_Click(object sender, EventArgs e)
    {
        Close();
    }

    // Menu Master > Barang: buka halaman master barang.
    private void mnuBarang_Click(object sender, EventArgs e)
    {
        Navigasi(btnNavMaster, _ucMaster, "Master Barang");
        _ucMaster?.Segarkan();
    }

    // Menu Master > Kategori: tampilkan sebaran kategori dari halaman master.
    private void mnuKategori_Click(object sender, EventArgs e)
    {
        Navigasi(btnNavMaster, _ucMaster, "Master Barang");
        if (_ucMaster == null) return;
        _ucMaster.Segarkan();
        _ucMaster.TampilkanStatistikKategori();
    }

    // Menu Transaksi > Baru: kosongkan keranjang dan buka halaman transaksi.
    private void mnuTransaksiBaru_Click(object sender, EventArgs e)
    {
        Navigasi(btnNavTransaksi, _ucTransaksi, "Transaksi");
        _ucTransaksi?.ResetTransaksi();
    }

    // Menu Transaksi > Riwayat: buka halaman riwayat.
    private void mnuRiwayat_Click(object sender, EventArgs e)
    {
        Navigasi(btnNavRiwayat, _ucRiwayat, "Riwayat");
    }

    // Menu Laporan > Harian: filter riwayat tanggal hari ini.
    private void mnuLaporanHarian_Click(object sender, EventArgs e)
    {
        Navigasi(btnNavRiwayat, _ucRiwayat, "Riwayat");
        _ucRiwayat?.TerapkanRentang(DateTime.Now.Date, DateTime.Now.Date);
    }

    // Menu Laporan > Bulanan: filter riwayat dari awal bulan berjalan.
    private void mnuLaporanBulanan_Click(object sender, EventArgs e)
    {
        DateTime awalBulan = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
        Navigasi(btnNavRiwayat, _ucRiwayat, "Riwayat");
        _ucRiwayat?.TerapkanRentang(awalBulan, DateTime.Now.Date);
    }

    // Menu Bantuan > Panduan: instruksi pemakaian singkat.
    private void mnuPanduan_Click(object sender, EventArgs e)
    {
        MessageBox.Show(
            "1. Master Barang: tambah, ubah, hapus barang dan nomor seri unit." + Environment.NewLine
            + "2. Transaksi: klik dua kali produk untuk memasukkan unit ke keranjang." + Environment.NewLine
            + "3. Atur diskon maksimal " + ((int)(DataManager.DISKON_MAKS * 100)) + "% lalu klik Bayar." + Environment.NewLine
            + "4. Pembayaran: pilih metode dan masukkan jumlah uang, kembalian dihitung otomatis." + Environment.NewLine
            + "5. Struk: cetak atau simpan, lalu lihat kembali lewat halaman Riwayat.",
            "Panduan RAF Projects", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // Menu Bantuan > Tentang: dialog identitas kelompok.
    private void mnuTentang_Click(object sender, EventArgs e)
    {
        using FormAbout about = new FormAbout();
        about.ShowDialog(this);
    }

    // Konfirmasi keluar sekali saja, dengan opsi Batal.
    private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (_bolehTutup) return;

        DialogResult jawab = MessageBox.Show(
            "Yakin keluar dari RAF Projects?", "Konfirmasi keluar",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (jawab == DialogResult.Yes)
        {
            _bolehTutup = true;
        }
        else
        {
            e.Cancel = true;
            lblStatusSiap.Text = "Keluar dibatalkan";
        }
    }
}
