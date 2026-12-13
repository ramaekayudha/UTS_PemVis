using RAF_Projects.Helpers;
using RAF_Projects.Models;

namespace RAF_Projects.Forms;

// Form pembuka: menampilkan branding sambil menunggu data siap (Kriteria 1 & 5).
public partial class FormSplash : Form
{
    private const int DURASI_MS = 2500;
    private int _elapsedMs = 0;

    public FormSplash()
    {
        InitializeComponent();
        DoubleBuffered = true;
    }

    // Load: pasang ikon jendela, logo, dan teks versi dari konstanta aplikasi.
    private void FormSplash_Load(object sender, EventArgs e)
    {
        ThemeHelper.PasangIkon(this);
        picLogoUnsia.Image = DataManager.LoadAssetImage("logo_unsia.png");
        picLogo.Image = DataManager.LoadAssetImage("logo.png");
        lblJudul.Text = DataManager.NAMA_TOKO + " v" + DataManager.VERSI;
        lblCopyright.Text = DataManager.NAMA_TOKO + " - " + DataManager.TAGLINE;
        ThemeHelper.Warnai(this);
        tmrSplash.Start();
    }

    // Timer 100ms: menghitung progres splash lalu membuka FormMain.
    private void tmrSplash_Tick(object sender, EventArgs e)
    {
        _elapsedMs += tmrSplash.Interval;

        if (_elapsedMs < DURASI_MS / 3) lblStatus.Text = "Memuat konfigurasi aplikasi...";
        else if (_elapsedMs < (DURASI_MS * 2) / 3) lblStatus.Text = "Membaca katalog barang...";
        else lblStatus.Text = "Menyiapkan antarmuka kasir...";

        if (_elapsedMs >= DURASI_MS)
        {
            tmrSplash.Stop();
            BukaFormMain();
        }
    }

    // Pindah ke form utama tanpa menghentikan message loop aplikasi.
    private void BukaFormMain()
    {
        try
        {
            FormMain main = new FormMain();
            main.FormClosed += (s, ev) => Close();
            Hide();
            main.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Gagal membuka layar utama:\n" + ex.Message,
                DataManager.NAMA_TOKO, MessageBoxButtons.OK, MessageBoxIcon.Error);
            Close();
        }
    }
}
