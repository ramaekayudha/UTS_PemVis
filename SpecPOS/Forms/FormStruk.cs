using SpecPOS.Helpers;
using SpecPOS.Models;

namespace SpecPOS.Forms;

// Custom dialog struk (Kriteria 6). Menerima objek Transaksi lewat constructor,
// menampilkan rincian monospace, dan opsional mencetaknya lewat PrintDocument.
public partial class FormStruk : Form
{
    private const int LEBAR = 50;
    private readonly Transaksi _transaksi;
    private string[] _barisCetak = Array.Empty<string>();
    private int _indeksCetak = 0;

    public FormStruk(Transaksi transaksi)
    {
        InitializeComponent();
        _transaksi = transaksi;
    }

    // Load: susun teks struk dari objek Transaksi.
    private void FormStruk_Load(object sender, EventArgs e)
    {
        ThemeHelper.PasangIkon(this);
        ThemeHelper.PasangHeader(pnlHeader, picLogo, lblInstitusi, lblJudul, lblJam);
        ThemeHelper.Warnai(this);
        lblFooter.Text = DataManager.NAMA_TOKO + " v" + DataManager.VERSI + " | © 2026 Kelompok 8";
        tmrJam.Start();
        lblJam.Text = DateTime.Now.ToString("HH\\:mm\\:ss");
        rtbStruk.Text = BangunStruk();
        rtbStruk.SelectionStart = 0;
    }

    // Timer 1 detik: jam realtime pada header dialog.
    private void tmrJam_Tick(object sender, EventArgs e)
    {
        lblJam.Text = DateTime.Now.ToString("HH\\:mm\\:ss");
    }

    // Bangun seluruh baris struk (header, item, ringkasan, footer).
    private string BangunStruk()
    {
        List<string> baris = new();
        baris.Add(Garis('='));
        baris.Add(Tengah(DataManager.NAMA_TOKO));
        baris.Add(Tengah("Point of Sale Spesialis Komputer & Spesifikasi"));
        baris.Add(Tengah(DataManager.ALAMAT_TOKO));
        baris.Add(Garis('='));
        baris.Add("No Transaksi : " + _transaksi.NoTransaksi);
        baris.Add("Tanggal      : " + _transaksi.Tanggal.ToString("dddd, dd MMMM yyyy HH\\:mm\\:ss"));
        baris.Add("Status       : " + _transaksi.Status);
        baris.Add(Garis('-'));
        baris.Add("Rincian unit terjual:");

        int nomor = 1;
        foreach (TransaksiItem item in _transaksi.Items)
        {
            Barang b = item.Barang;
            baris.Add((nomor.ToString() + ".").PadRight(4) + Potong(b.Nama, LEBAR - 4));
            baris.Add("    " + b.Kode + " | SN: " + item.SerialNumber);
            baris.Add("    Garansi s/d " + item.TanggalGaransiAkhir.ToString("dd-MM-yyyy")
                + " (" + item.HitungStatusGaransi(_transaksi.Tanggal) + ")");
            baris.Add("    " + CurrencyHelper.ToRupiah(item.Harga).PadLeft(LEBAR - 4));
            nomor++;
        }

        baris.Add(Garis('-'));
        int diskonPersen = 0;
        if (_transaksi.Subtotal > 0)
            diskonPersen = (int)Math.Round(_transaksi.Diskon * 100 / _transaksi.Subtotal);

        baris.Add(Pasangkan("Subtotal", CurrencyHelper.ToRupiah(_transaksi.Subtotal)));
        baris.Add(Pasangkan("Diskon " + diskonPersen.ToString() + "%", "- " + CurrencyHelper.ToRupiah(_transaksi.Diskon)));
        baris.Add(Pasangkan("PPN " + ((int)(DataManager.PPN * 100)).ToString() + "%", CurrencyHelper.ToRupiah(_transaksi.Pajak)));
        baris.Add(Garis('-'));
        baris.Add(Pasangkan("TOTAL", CurrencyHelper.ToRupiah(_transaksi.Total)));
        baris.Add(Pasangkan("Bayar (" + _transaksi.Metode + ")", CurrencyHelper.ToRupiah(_transaksi.Bayar)));
        baris.Add(Pasangkan("Kembalian", CurrencyHelper.ToRupiah(_transaksi.Kembalian)));
        baris.Add(Garis('-'));

        if (!string.IsNullOrWhiteSpace(_transaksi.Catatan))
        {
            baris.Add("Catatan :");
            baris.Add(Potong(_transaksi.Catatan, LEBAR));
        }

        baris.Add(Garis('='));
        baris.Add(Tengah("Terima kasih telah berbelanja"));
        baris.Add(Tengah("Barang yang sudah dibeli tidak dapat ditukar"));
        baris.Add(Tengah("- " + DataManager.NAMA_TOKO + " v" + DataManager.VERSI + " -"));

        return string.Join(Environment.NewLine, baris);
    }

    // Garis pemisah sepanjang lebar struk.
    private static string Garis(char simbol)
    {
        return new string(simbol, LEBAR);
    }

    // Teks rata tengah pada lebar struk.
    private static string Tengah(string teks)
    {
        if (teks.Length >= LEBAR) return Potong(teks, LEBAR);
        int kiri = (LEBAR - teks.Length) / 2;
        return teks.PadLeft(kiri + teks.Length).PadRight(LEBAR);
    }

    // Potong teks agar tidak merusak format monospace struk.
    private static string Potong(string teks, int lebar)
    {
        if (string.IsNullOrEmpty(teks)) return string.Empty;
        return teks.Length <= lebar ? teks.PadRight(lebar) : teks.Substring(0, lebar);
    }

    // Baris "label ......... nilai" rata kanan.
    private static string Pasangkan(string label, string nilai)
    {
        int sisa = LEBAR - nilai.Length;
        if (sisa < label.Length + 1) sisa = label.Length + 1;
        return label.PadRight(sisa) + nilai;
    }

    // Cetak: kirim struk ke printer default, tangani jika printer tidak ada.
    private void btnCetak_Click(object sender, EventArgs e)
    {
        if (!PrinterTersedia())
        {
            MessageBox.Show("Tidak ada printer terpasang di komputer ini.\n"
                + "Struk tetap bisa dibaca di layar atau disalin manual.",
                "Cetak struk", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _barisCetak = rtbStruk.Lines;
        _indeksCetak = 0;

        try
        {
            printStruk.Print();
            MessageBox.Show("Struk berhasil dikirim ke printer default.",
                "Cetak struk", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Struk gagal dicetak: " + ex.Message
                + "\nPastikan printer sudah terpasang dan aktif.",
                "Cetak struk", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Cek daftar printer bawaan sistem; gagal total dianggap tanpa printer.
    private static bool PrinterTersedia()
    {
        try
        {
            return System.Drawing.Printing.PrinterSettings.InstalledPrinters.Count > 0;
        }
        catch
        {
            return false;
        }
    }

    // PrintPage: gambar struk per halaman (14 pt per baris).
    private void printStruk_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
    {
        using Font font = new Font("Consolas", 9f);
        float y = 20f;
        const float tinggiBaris = 14f;
        float batas = e.PageSettings.PrintableArea.Height - 20f;

        while (_indeksCetak < _barisCetak.Length && y < batas)
        {
            e.Graphics.DrawString(_barisCetak[_indeksCetak], font, System.Drawing.Brushes.Black, 20f, y);
            _indeksCetak++;
            y += tinggiBaris;
        }

        e.HasMorePages = _indeksCetak < _barisCetak.Length;
    }

    // Tutup dialog struk dengan DialogResult.OK.
    private void btnTutup_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.OK;
    }
}
