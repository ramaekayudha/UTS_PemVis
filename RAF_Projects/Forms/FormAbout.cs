using RAF_Projects.Helpers;
using RAF_Projects.Models;

namespace RAF_Projects.Forms;

// Form identitas tugas: institusi, mata kuliah, dosen, dan anggota kelompok.
public partial class FormAbout : Form
{
    public FormAbout()
    {
        InitializeComponent();
        DoubleBuffered = true;
    }

    // Load: pasang tema hero, logo aplikasi, versi aplikasi, dan daftar anggota kelompok.
    private void FormAbout_Load(object sender, EventArgs e)
    {
        ThemeHelper.PasangIkon(this);
        ThemeHelper.PasangHeader(pnlHeader, picLogoHeader, lblInstitusi, lblJudul, lblJam);
        picLogo.Image = DataManager.LoadAssetImage("logo.png");
        picLogoUnsia.Image = DataManager.LoadAssetImage("logo_unsia.png");
        ThemeHelper.Warnai(this);

        lblVersi.Text = DataManager.NAMA_TOKO + " v" + DataManager.VERSI;
        lblTagline.Text = DataManager.NAMA_TOKO + " - " + DataManager.TAGLINE;
        lblFooter.Text = DataManager.NAMA_TOKO + " v" + DataManager.VERSI + " | © 2026 Kelompok 8";

        dgvAnggota.Rows.Add("Rama Eka Yudha", "250401010385", "Developer & Designer UI");
        dgvAnggota.Rows.Add("Aditya Nanda", "250401010388", "Developer & Database JSON");
        dgvAnggota.Rows.Add("Febryadi Artha Diansyah", "250401010404", "Developer & QA Tester");

        tmrJam.Start();
        lblJam.Text = DateTime.Now.ToString("HH\\:mm\\:ss");
    }

    // Timer 1 detik: jam realtime pada header.
    private void tmrJam_Tick(object sender, EventArgs e)
    {
        lblJam.Text = DateTime.Now.ToString("HH\\:mm\\:ss");
    }

    // Tutup form tentang.
    private void btnTutup_Click(object sender, EventArgs e)
    {
        Close();
    }
}
