using SpecPOS.Models;

namespace SpecPOS.Forms;

// Form identitas tugas: institusi, mata kuliah, dosen, dan anggota kelompok.
public partial class FormAbout : Form
{
    public FormAbout()
    {
        InitializeComponent();
    }

    // Load: pasang logo, versi aplikasi, dan daftar anggota kelompok.
    private void FormAbout_Load(object sender, EventArgs e)
    {
        picLogoHeader.Image = DataManager.LoadAssetImage("logo_unsia.png");
        picLogoUnsia.Image = DataManager.LoadAssetImage("logo_unsia.png");
        picLogo.Image = DataManager.LoadAssetImage("logo.png");

        lblVersi.Text = DataManager.NAMA_TOKO + " v" + DataManager.VERSI;
        lblFooter.Text = DataManager.NAMA_TOKO + " v" + DataManager.VERSI + " | © 2026 Kelompok 8";

        dgvAnggota.Rows.Add("Rama Eka Yudha", "250401010385", "Pengembang utama");
        dgvAnggota.Rows.Add("Aditya Nanda", "250401010388", "Database & uji fungsi");
        dgvAnggota.Rows.Add("Febryadi Artha Diansyah", "250401010404", "Dokumentasi & UI");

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
