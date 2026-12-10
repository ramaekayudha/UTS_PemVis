using System.Globalization;
using SpecPOS.Models;

namespace SpecPOS.Forms;

// Form induk: menu, toolbar, tab, dan dashboard (Kriteria 2, 3, 4, 7, 9).
public partial class FormMain : Form
{
    private static readonly CultureInfo CULTURE_ID = CultureInfo.GetCultureInfo("id-ID");

    private FormTransaksi _formTransaksi;
    private FormMasterBarang _formMaster;
    private FormRiwayat _formRiwayat;
    private bool _bolehTutup = false;

    public FormMain()
    {
        InitializeComponent();
    }

    // Load: muat master data dari JSON, sematkan form anak, lalu isi dashboard.
    private void FormMain_Load(object sender, EventArgs e)
    {
        picLogo.Image = DataManager.LoadAssetImage("logo_unsia.png");
        picLogoDashboard.Image = DataManager.LoadAssetImage("logo.png");
        lblStatusVersi.Text = "SpecPOS v" + DataManager.VERSI + " | © 2026 Kelompok 8";

        if (!MuatData()) return;

        PasangFormAnak();

        tmrJam.Start();
        PerbaruiJam();
        MuatDashboard();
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

    // Tanam tiga form kerja ke dalam TabPage sebagai child control.
    private void PasangFormAnak()
    {
        _formTransaksi = new FormTransaksi();
        _formMaster = new FormMasterBarang();
        _formRiwayat = new FormRiwayat();

        _formMaster.DataBerubah += FormAnak_DataBerubah;
        _formTransaksi.TransaksiSelesai += FormTransaksi_TransaksiSelesai;

        Sematkan(_formTransaksi, tabTransaksi);
        Sematkan(_formMaster, tabMaster);
        Sematkan(_formRiwayat, tabRiwayat);
    }

    private static void Sematkan(Form anak, TabPage halaman)
    {
        anak.TopLevel = false;
        anak.FormBorderStyle = FormBorderStyle.None;
        anak.Dock = DockStyle.Fill;
        halaman.Controls.Add(anak);
        anak.Show();
    }

    // Master barang berubah: segarkan katalog transaksi dan dashboard.
    private void FormAnak_DataBerubah(object sender, EventArgs e)
    {
        _formTransaksi?.Segarkan();
        MuatDashboard();
        lblStatusSiap.Text = "Katalog diperbarui: " + DataManager.DaftarBarang.Count + " SKU";
    }

    // Transaksi selesai: segarkan master, riwayat, dan dashboard.
    private void FormTransaksi_TransaksiSelesai(object sender, EventArgs e)
    {
        _formMaster?.Segarkan();
        _formRiwayat?.Segarkan();
        MuatDashboard();
        lblStatusSiap.Text = "Transaksi tersimpan — "
            + FormTransaksi.RiwayatTransaksi.Count + " nota tercatat";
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

    // Ringkasan dashboard: SKU, unit, stok kritis, dan omzet hari ini.
    private void MuatDashboard()
    {
        List<Barang> katalog = DataManager.DaftarBarang;

        int sku = katalog.Count;
        int unit = 0;
        int tersedia = 0;
        int menipis = 0;
        int habis = 0;
        int sinkron = 0;

        foreach (Barang b in katalog)
        {
            unit += b.Stok;
            if (b.Stok == 0) habis++; else tersedia++;
            if (b.Stok > 0 && b.Stok <= 2) menipis++;
            if (b.SerialNumbers.Count == b.Stok) sinkron++;
        }

        int rataUnit = sku > 0 ? unit / sku : 0;
        int sisaUnit = sku > 0 ? unit % sku : 0;
        int transaksiHari = FormTransaksi.HitungTransaksi(DateTime.Now);
        decimal omzetHari = FormTransaksi.TotalOmzet(DateTime.Now);

        lstRingkasan.Items.Clear();
        lstRingkasan.Items.Add("Total SKU             : " + sku);
        lstRingkasan.Items.Add("Total unit fisik     : " + unit);
        lstRingkasan.Items.Add("Rata-rata unit per SKU: " + rataUnit + " (sisa " + sisaUnit + " unit)");
        lstRingkasan.Items.Add("SKU tersedia          : " + tersedia);
        lstRingkasan.Items.Add("SKU menipis (<= 2)    : " + menipis);
        lstRingkasan.Items.Add("SKU habis             : " + habis);
        lstRingkasan.Items.Add("Transaksi hari ini    : " + transaksiHari);
        lstRingkasan.Items.Add("Omzet hari ini        : Rp " + omzetHari.ToString("N0", CULTURE_ID));
        lstRingkasan.Items.Add("Total transaksi       : " + FormTransaksi.RiwayatTransaksi.Count);

        prgSku.Maximum = Math.Max(1, sku);
        prgSku.Value = Math.Min(tersedia, prgSku.Maximum);
        lblJudulSku.Text = "SKU dengan stok tersedia: " + tersedia + " / " + sku;

        prgSerial.Maximum = Math.Max(1, sku);
        prgSerial.Value = Math.Min(sinkron, prgSerial.Maximum);
        lblJudulSerial.Text = "Stok sinkron dengan nomor seri: " + sinkron + " / " + sku;

        lblCatatan.Text = "PPN " + ((int)(DataManager.PPN * 100)).ToString() + "% | diskon maksimal "
            + ((int)(DataManager.DISKON_MAKS * 100)).ToString() + "% | " + DataManager.ALAMAT_TOKO;
    }

    // Pindah tab: perbarui teks status dan muat ulang isi tab terkait.
    private void tabMain_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblStatusSiap.Text = "Aktif: " + tabMain.SelectedTab.Text;
        if (tabMain.SelectedTab == tabDashboard) MuatDashboard();
        if (tabMain.SelectedTab == tabRiwayat) _formRiwayat?.Segarkan();
    }

    // Menu File > Logout: akhiri sesi Admin dan kosongkan transaksi berjalan.
    private void mnuLogout_Click(object sender, EventArgs e)
    {
        DialogResult jawab = MessageBox.Show(
            "Akhiri sesi Admin dan kosongkan transaksi berjalan?",
            "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (jawab == DialogResult.No) return;

        _formTransaksi?.ResetTransaksi();
        tabMain.SelectedTab = tabDashboard;
        lblStatusUser.Text = "User: -";
        lblStatusSiap.Text = "Sesi Admin diakhiri";
        MuatDashboard();
        MessageBox.Show("Sesi Admin telah diakhiri.", "Logout",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // Menu File > Keluar: tutup aplikasi lewat FormClosing.
    private void mnuKeluar_Click(object sender, EventArgs e)
    {
        Close();
    }

    // Menu Master > Barang: buka tab master barang.
    private void mnuBarang_Click(object sender, EventArgs e)
    {
        tabMain.SelectedTab = tabMaster;
        _formMaster?.Segarkan();
    }

    // Menu Master > Kategori: tampilkan sebaran kategori dari form master.
    private void mnuKategori_Click(object sender, EventArgs e)
    {
        if (_formMaster == null) return;
        _formMaster.Segarkan();
        _formMaster.TampilkanStatistikKategori();
    }

    // Menu Transaksi > Baru: kosongkan keranjang dan pindah ke tab transaksi.
    private void mnuTransaksiBaru_Click(object sender, EventArgs e)
    {
        tabMain.SelectedTab = tabTransaksi;
        _formTransaksi?.ResetTransaksi();
    }

    // Menu Transaksi > Riwayat: buka tab riwayat.
    private void mnuRiwayat_Click(object sender, EventArgs e)
    {
        tabMain.SelectedTab = tabRiwayat;
    }

    // Menu Laporan > Harian: filter riwayat tanggal hari ini.
    private void mnuLaporanHarian_Click(object sender, EventArgs e)
    {
        tabMain.SelectedTab = tabRiwayat;
        _formRiwayat?.TerapkanRentang(DateTime.Now.Date, DateTime.Now.Date);
    }

    // Menu Laporan > Bulanan: filter riwayat dari awal bulan berjalan.
    private void mnuLaporanBulanan_Click(object sender, EventArgs e)
    {
        DateTime awalBulan = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
        tabMain.SelectedTab = tabRiwayat;
        _formRiwayat?.TerapkanRentang(awalBulan, DateTime.Now.Date);
    }

    // Menu Bantuan > Panduan: instruksi pemakaian singkat.
    private void mnuPanduan_Click(object sender, EventArgs e)
    {
        MessageBox.Show(
            "1. Master Barang: tambah, ubah, hapus barang dan nomor seri unit." + Environment.NewLine
            + "2. Transaksi: klik dua kali produk untuk memasukkan unit ke keranjang." + Environment.NewLine
            + "3. Atur diskon maksimal " + ((int)(DataManager.DISKON_MAKS * 100)) + "% lalu klik Bayar." + Environment.NewLine
            + "4. Pembayaran: pilih metode dan masukkan jumlah uang, kembalian dihitung otomatis." + Environment.NewLine
            + "5. Struk: cetak atau simpan, lalu lihat kembali lewat tab Riwayat.",
            "Panduan SpecPOS", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // Menu Bantuan > Tentang: dialog identitas kelompok.
    private void mnuTentang_Click(object sender, EventArgs e)
    {
        using FormAbout about = new FormAbout();
        about.ShowDialog(this);
    }

    // Toolbar Barang Baru: fokus tab master lalu kosongkan isian.
    private void tsbBarang_Click(object sender, EventArgs e)
    {
        tabMain.SelectedTab = tabMaster;
        lblStatusSiap.Text = "Siap menambah barang baru";
    }

    // Toolbar Transaksi Baru: sama seperti menu Transaksi > Baru.
    private void tsbTransaksi_Click(object sender, EventArgs e)
    {
        mnuTransaksiBaru_Click(sender, e);
    }

    // Toolbar Riwayat: sama seperti menu Transaksi > Riwayat.
    private void tsbRiwayat_Click(object sender, EventArgs e)
    {
        mnuRiwayat_Click(sender, e);
    }

    // Toolbar Keluar: sama seperti menu File > Keluar.
    private void tsbKeluar_Click(object sender, EventArgs e)
    {
        Close();
    }

    // Konfirmasi keluar sekali saja, dengan opsi Batal.
    private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (_bolehTutup) return;

        DialogResult jawab = MessageBox.Show(
            "Yakin keluar dari SpecPOS?", "Konfirmasi keluar",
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
