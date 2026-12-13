using RAF_Projects.Helpers;
using RAF_Projects.Models;

namespace RAF_Projects.Forms;

// Custom dialog pembayaran (Kriteria 6). Dipanggil dengan ShowDialog() dari
// UcTransaksi; hasil dibaca dari properti publik setelah DialogResult.OK.
public partial class FormPembayaran : Form
{
    private readonly decimal _total;

    public decimal TotalBayar { get; private set; }
    public decimal JumlahBayar { get; private set; }
    public decimal Kembalian { get; private set; }
    public MetodePembayaran Metode { get; private set; } = MetodePembayaran.Tunai;
    public string Catatan { get; private set; } = string.Empty;

    // Constructor dialog menerima total tagihan dari form transaksi.
    public FormPembayaran(decimal total)
    {
        InitializeComponent();
        DoubleBuffered = true;
        _total = total;
        TotalBayar = total;
    }

    // Load: isi combo metode dari enum dan set nominal awal.
    private void FormPembayaran_Load(object sender, EventArgs e)
    {
        ThemeHelper.PasangIkon(this);
        ThemeHelper.PasangHeader(pnlHeader, picLogo, lblInstitusi, lblJudul, lblJam);
        ThemeHelper.Warnai(this);
        lblFooter.Text = DataManager.NAMA_TOKO + " v" + DataManager.VERSI + " | © 2026 Kelompok 8";
        tmrJam.Start();
        lblJam.Text = DateTime.Now.ToString("HH\\:mm\\:ss");

        lblTotal.Text = CurrencyHelper.ToRupiah(_total);
        cmbMetode.Items.Clear();
        foreach (string nama in Enum.GetNames(typeof(MetodePembayaran))) cmbMetode.Items.Add(nama);
        cmbMetode.SelectedIndex = 0;

        numBayar.Value = Math.Min(_total, numBayar.Maximum);
        HitungKembalian();
    }

    // Timer 1 detik: jam realtime pada header dialog.
    private void tmrJam_Tick(object sender, EventArgs e)
    {
        lblJam.Text = DateTime.Now.ToString("HH\\:mm\\:ss");
    }

    // ValueChanged: kembalian dihitung setiap nominal bayar diubah (Kriteria 9).
    private void numBayar_ValueChanged(object sender, EventArgs e)
    {
        HitungKembalian();
    }

    // Hitung selisih bayar - total memakai pengurangan desimal.
    private void HitungKembalian()
    {
        decimal kembalian = numBayar.Value - _total;
        lblKembalian.Text = kembalian < 0
            ? "Kurang " + CurrencyHelper.ToRupiah(Math.Abs(kembalian))
            : CurrencyHelper.ToRupiah(kembalian);
    }

    // Uang Pas: isi nominal bayar sama dengan total.
    private void btnUangPas_Click(object sender, EventArgs e)
    {
        numBayar.Value = Math.Min(_total, numBayar.Maximum);
    }

    // SelectedIndexChanged: metode non-tunai memakai nominal pas.
    private void cmbMetode_SelectedIndexChanged(object sender, EventArgs e)
    {
        bool tunai = cmbMetode.SelectedIndex == 0;
        numBayar.Enabled = tunai;
        mtbReferensi.Enabled = !tunai;
        btnUangPas.Enabled = tunai;

        if (!tunai) numBayar.Value = Math.Min(_total, numBayar.Maximum);
    }

    // OK: validasi nominal dan referensi, lalu tutup dengan DialogResult.OK.
    private void btnOK_Click(object sender, EventArgs e)
    {
        if (cmbMetode.SelectedIndex < 0)
        {
            MessageBox.Show("Metode pembayaran belum dipilih.", "Data belum lengkap",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            DialogResult = DialogResult.None;
            return;
        }

        MetodePembayaran metode = (MetodePembayaran)cmbMetode.SelectedIndex;

        if (metode == MetodePembayaran.Tunai && numBayar.Value < _total)
        {
            MessageBox.Show("Uang bayar kurang " + CurrencyHelper.ToRupiah(_total - numBayar.Value)
                + ".\nTambah nominal bayar atau batalkan transaksi.",
                "Uang kurang", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            DialogResult = DialogResult.None;
            return;
        }

        if (metode != MetodePembayaran.Tunai && !Validator.IsNumeric(mtbReferensi.Text))
        {
            MessageBox.Show("Nomor referensi " + metode + " belum diisi lengkap (12 digit angka).",
                "Referensi tidak valid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            DialogResult = DialogResult.None;
            return;
        }

        decimal bayar = numBayar.Value;
        decimal kembali = bayar - _total;

        string catatan = txtCatatan.Text.Trim();
        if (metode != MetodePembayaran.Tunai)
        {
            string refBersih = mtbReferensi.Text.Replace(" ", string.Empty);
            catatan = string.IsNullOrEmpty(catatan)
                ? "Ref: " + refBersih
                : catatan + " | Ref: " + refBersih;
        }

        JumlahBayar = bayar;
        Kembalian = kembali;
        Metode = metode;
        Catatan = catatan;
        DialogResult = DialogResult.OK;
    }

    // Batal: tutup dialog tanpa menyimpan pembayaran.
    private void btnBatal_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
    }
}
