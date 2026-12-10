using System.Globalization;
using SpecPOS.Helpers;
using SpecPOS.Models;

namespace SpecPOS.Forms;

// Halaman dashboard: ringkasan penjualan dan indikator katalog (Kriteria 7, 8).
public partial class UcDashboard : UserControl
{
    private const int STOK_MENIPIS = 2;
    private static readonly CultureInfo CULTURE_ID = CultureInfo.GetCultureInfo("id-ID");

    public UcDashboard()
    {
        InitializeComponent();
        DoubleBuffered = true;
    }

    private void UcDashboard_Load(object sender, EventArgs e)
    {
        ThemeHelper.Warnai(this);
        picLogoDash.Image = DataManager.LoadAssetImage("logo.png");
        MuatDashboard();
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

        lblJudulSku.Text = "SKU dengan stok tersedia: " + tersedia.ToString() + " dari " + sku.ToString();
        lblJudulSerial.Text = "Stok sinkron dengan nomor seri: " + sinkron.ToString() + " dari " + sku.ToString();
        prgSku.Maximum = Math.Max(sku, 1);
        prgSku.Value = Math.Min(tersedia, prgSku.Maximum);
        prgSerial.Maximum = Math.Max(sku, 1);
        prgSerial.Value = Math.Min(sinkron, prgSerial.Maximum);

        lblCatatan.Text = "PPN " + ((int)(DataManager.PPN * 100)).ToString() + "% | diskon maksimal "
            + ((int)(DataManager.DISKON_MAKS * 100)).ToString() + "% | " + DataManager.ALAMAT_TOKO;
    }
}
