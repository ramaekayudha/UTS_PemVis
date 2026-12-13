using RAF_Projects.Helpers;
using RAF_Projects.Models;

namespace RAF_Projects.Forms;

// Custom dialog (Kriteria 6): user memilih unit fisik berdasarkan nomor seri.
// Hasil dikembalikan lewat DialogResult + properti publik SelectedSerial.
public partial class FormPilihSerial : Form
{
    private readonly Barang _barang;

    // Nomor seri yang dipilih purchaser, dibaca UcTransaksi setelah ShowDialog.
    public string SelectedSerial { get; private set; } = string.Empty;

    public FormPilihSerial(Barang barang)
    {
        InitializeComponent();
        DoubleBuffered = true;
        _barang = barang;
    }

    // Load: isi identitas barang dan daftar nomor seri yang masih tersedia.
    private void FormPilihSerial_Load(object sender, EventArgs e)
    {
        ThemeHelper.PasangIkon(this);
        ThemeHelper.PasangHeader(pnlHeader, picLogo, lblInstitusi, lblJudul, lblJam);
        ThemeHelper.Warnai(this);
        lblFooter.Text = DataManager.NAMA_TOKO + " v" + DataManager.VERSI + " | © 2026 Kelompok 8";
        tmrJam.Start();
        lblJam.Text = DateTime.Now.ToString("HH\\:mm\\:ss");

        lblNmBarang.Text = _barang.Kode + " — " + _barang.Nama;
        lblSpesifikasi.Text = _barang.Spesifikasi;
        lblHarga.Text = CurrencyHelper.ToRupiah(_barang.Harga);
        lblGaransi.Text = "Garansi " + _barang.GaransiBulan.ToString() + " bulan";

        lstSerial.Items.Clear();
        foreach (string sn in _barang.SerialNumbers) lstSerial.Items.Add(sn);

        if (lstSerial.Items.Count > 0) lstSerial.SelectedIndex = 0;
        else lblPetunjuk.Text = "Tidak ada unit fisik tersedia untuk barang ini.";
    }

    // Timer 1 detik: jam realtime pada header dialog.
    private void tmrJam_Tick(object sender, EventArgs e)
    {
        lblJam.Text = DateTime.Now.ToString("HH\\:mm\\:ss");
    }

    // Pilih: kembalikan nomor seri terpilih ke form pemanggil.
    private void btnPilih_Click(object sender, EventArgs e)
    {
        if (lstSerial.SelectedIndex < 0)
        {
            MessageBox.Show("Silakan pilih salah satu nomor seri unit fisik.",
                "Belum ada pilihan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            DialogResult = DialogResult.None;
            return;
        }

        SelectedSerial = lstSerial.SelectedItem.ToString();
        DialogResult = DialogResult.OK;
    }

    // DoubleClick pada ListBox dianggap sama dengan menekan tombol Pilih.
    private void lstSerial_DoubleClick(object sender, EventArgs e)
    {
        btnPilih_Click(sender, e);
    }

    // Batal: tutup dialog tanpa mengubah keranjang.
    private void btnBatal_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
    }
}
