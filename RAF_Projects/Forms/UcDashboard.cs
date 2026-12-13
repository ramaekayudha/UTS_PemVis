using System.Globalization;
using RAF_Projects.Helpers;
using RAF_Projects.Models;

namespace RAF_Projects.Forms;

// Halaman dashboard: ringkasan penjualan dan indikator katalog (Kriteria 7, 8).
public partial class UcDashboard : UserControl
{
    private const int STOK_MENIPIS = 2;

    // Tambahan tinggi kartu: padding GroupBox + tinggi judul group (caption).
    private const int TAMBAH_TINGGI_KARTU = 46;
    private static readonly CultureInfo CULTURE_ID = CultureInfo.GetCultureInfo("id-ID");

    public UcDashboard()
    {
        InitializeComponent();
        DoubleBuffered = true;
    }

    private void UcDashboard_Load(object sender, EventArgs e)
    {
        ThemeHelper.Warnai(this);
        MuatDashboard();
        RingkasKartu();
    }

    // Kartu diringkas mengikuti isi tabelnya, sehingga tidak ada ruang kosong
    // besar di bawah data. Tinggi baris kartu dihitung ulang dari ukuran isi.
    private void RingkasKartu()
    {
        int lebarRingkasan = Math.Max(grpRingkasan.Width, 240);
        int tinggiRingkasan = tlpRingkasan.GetPreferredSize(new Size(lebarRingkasan, 0)).Height + TAMBAH_TINGGI_KARTU;

        int lebarIndikator = Math.Max(grpIndikator.Width, 240);
        int tinggiIndikator = tlpIndikator.GetPreferredSize(new Size(lebarIndikator, 0)).Height + TAMBAH_TINGGI_KARTU;

        grpRingkasan.Height = tinggiRingkasan;
        grpIndikator.Height = tinggiIndikator;
        tlpDash.RowStyles[2] = new RowStyle(SizeType.Absolute, Math.Max(tinggiRingkasan, tinggiIndikator));
    }

    // Hitung ulang seluruh angka ringkasan dari master data dan riwayat.
    public void MuatDashboard()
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
            if (b.Stok <= 0) habis++;
            else if (b.Stok <= STOK_MENIPIS) menipis++;
            else tersedia++;

            if (b.Stok == b.SerialNumbers.Count) sinkron++;
        }

        int transaksiHari = UcTransaksi.HitungTransaksi(DateTime.Now);
        decimal omzetHari = UcTransaksi.TotalOmzet(DateTime.Now);

        int rataUnit = sku > 0 ? unit / sku : 0;
        int sisaUnit = sku > 0 ? unit % sku : 0;

        lblValSku.Text = sku.ToString("N0", CULTURE_ID);
        lblValUnit.Text = unit.ToString("N0", CULTURE_ID);
        lblValRata.Text = rataUnit.ToString("N0", CULTURE_ID) + " unit (sisa "
            + sisaUnit.ToString("N0", CULTURE_ID) + ")";
        lblValTersedia.Text = tersedia.ToString("N0", CULTURE_ID);
        lblValMenipis.Text = menipis.ToString("N0", CULTURE_ID);
        lblValHabis.Text = habis.ToString("N0", CULTURE_ID);
        lblValTransaksi.Text = transaksiHari.ToString("N0", CULTURE_ID);
        lblValOmzet.Text = "Rp " + omzetHari.ToString("N0", CULTURE_ID);
        lblValTotal.Text = UcTransaksi.RiwayatTransaksi.Count.ToString("N0", CULTURE_ID);

        lblValMenipis.ForeColor = menipis > 0 ? ThemeHelper.Aksen : ThemeHelper.Teks;
        lblValHabis.ForeColor = habis > 0 ? ThemeHelper.Aksen : ThemeHelper.Teks;

        int persenSku = Persen(tersedia, sku);
        int persenSerial = Persen(sinkron, sku);

        lblJudulSku.Text = "SKU dengan stok tersedia: " + tersedia.ToString("N0", CULTURE_ID)
            + " dari " + sku.ToString("N0", CULTURE_ID);
        lblJudulSerial.Text = "Stok sinkron dengan nomor seri: " + sinkron.ToString("N0", CULTURE_ID)
            + " dari " + sku.ToString("N0", CULTURE_ID);
        prgSku.Value = persenSku;
        prgSerial.Value = persenSerial;
        lblPersenSku.Text = persenSku.ToString("N0", CULTURE_ID) + "%";
        lblPersenSerial.Text = persenSerial.ToString("N0", CULTURE_ID) + "%";

        lblCatatan.Text = "PPN " + ((int)(DataManager.PPN * 100)).ToString() + "% | diskon maksimal "
            + ((int)(DataManager.DISKON_MAKS * 100)).ToString() + "% | " + DataManager.ALAMAT_TOKO;
    }

    // Konversi jumlah menjadi persen 0..100 agar ProgressBar selalu Maximum = 100.
    private static int Persen(int bagian, int total)
    {
        if (total <= 0) return 0;
        int hasil = (int)((bagian / (double)total) * 100.0);
        return hasil < 0 ? 0 : (hasil > 100 ? 100 : hasil);
    }
}
