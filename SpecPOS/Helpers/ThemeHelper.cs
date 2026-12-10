using System.Drawing;
using System.IO;
using System.Windows.Forms;
using SpecPOS.Models;

namespace SpecPOS.Helpers;

// Pusat tema visual SpecPOS: header hero, strip judul tab, warna tombol,
// gaya DataGridView, dan icon aplikasi. Dipanggil dari Form_*Load tiap form.
public static class ThemeHelper
{
    // Palet design system SpecPOS.
    public static readonly Color Primer = Color.FromArgb(13, 71, 161);
    public static readonly Color Aksen = Color.FromArgb(255, 111, 0);
    public static readonly Color Teks = Color.FromArgb(33, 33, 33);
    public static readonly Color TeksPudar = Color.FromArgb(97, 97, 97);
    public static readonly Color LatarLembut = Color.FromArgb(245, 249, 255);
    public static readonly Color BiruMuda = Color.FromArgb(187, 222, 251);
    public static readonly Color OranyeMuda = Color.FromArgb(255, 204, 128);
    public static readonly Color BiruSedang = Color.FromArgb(21, 101, 192);
    public const int TINGGI_HEADER = 76;
    public const int TINGGI_STRIP = 48;
    public const string TAG_NAV = "navigasi-sidebar";

    private static Icon _ikonAplikasi = null;

    // Header utama: logo SpecPOS sebagai hero di kiri, logo UNSIA kecil di kanan.
    // Seluruh koordinat dihitung dari lebar panel agar judul tidak pernah terpotong.
    public static void PasangHeader(Panel pnl, PictureBox picLogo, Label lblInstitusi, Label lblJudul, Label lblJam)
    {
        int lebar = pnl.Width > 200 ? pnl.Width : 640;
        const int margin = 16;

        pnl.Height = TINGGI_HEADER;
        pnl.BackColor = Primer;

        picLogo.Image = DataManager.LoadAssetImage("logo.png");
        picLogo.Location = new Point(margin - 2, 12);
        picLogo.Size = new Size(52, 52);
        picLogo.SizeMode = PictureBoxSizeMode.Zoom;
        picLogo.Anchor = AnchorStyles.Top | AnchorStyles.Left;

        // Logo institusi diperbesar supaya identitas kampus terlihat jelas.
        PictureBox unsia = new PictureBox();
        unsia.Name = "picLogoUnsiaHeader";
        unsia.Image = DataManager.LoadAssetImage("logo_unsia.png");
        unsia.SizeMode = PictureBoxSizeMode.Zoom;
        unsia.TabStop = false;
        unsia.Size = new Size(45, 45);
        unsia.Location = new Point(lebar - margin - 45, 15);
        unsia.Anchor = AnchorStyles.Top | AnchorStyles.Right;

        // FormMain menampilkan tanggal penuh, dialog hanya jam.
        int blokLebar = lebar >= 900 ? 260 : (lebar >= 560 ? 190 : 150);
        int blokX = unsia.Left - 10 - blokLebar;

        lblJam.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        lblJam.ForeColor = Color.White;
        lblJam.BackColor = Color.Transparent;
        lblJam.UseMnemonic = false;
        lblJam.TextAlign = ContentAlignment.MiddleRight;
        lblJam.Size = new Size(blokLebar, 22);
        lblJam.Location = new Point(blokX, 20);
        lblJam.Anchor = AnchorStyles.Top | AnchorStyles.Right;

        lblInstitusi.Font = new Font("Segoe UI", 7F, FontStyle.Bold);
        lblInstitusi.ForeColor = BiruMuda;
        lblInstitusi.BackColor = Color.Transparent;
        lblInstitusi.UseMnemonic = false;
        lblInstitusi.AutoEllipsis = true;
        lblInstitusi.TextAlign = ContentAlignment.MiddleRight;
        lblInstitusi.Size = new Size(blokLebar, 16);
        lblInstitusi.Location = new Point(blokX, 44);
        lblInstitusi.Anchor = AnchorStyles.Top | AnchorStyles.Right;

        // Kolom kiri dipakai bersama merek dan judul halaman.
        int kolomKiri = picLogo.Right + 10;
        int lebarKolom = blokX - 10 - kolomKiri;
        if (lebarKolom < 150) lebarKolom = 150;

        Label hero = new Label();
        hero.Name = "lblHero";
        hero.Text = DataManager.NAMA_TOKO;
        hero.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
        hero.ForeColor = Color.White;
        hero.BackColor = Color.Transparent;
        hero.UseMnemonic = false;
        hero.TextAlign = ContentAlignment.MiddleCenter;
        hero.Padding = new Padding(0, 10, 0, 10);
        hero.Location = new Point(kolomKiri, 0);
        hero.Size = new Size(lebarKolom, 52);
        hero.Anchor = AnchorStyles.Top | AnchorStyles.Left;

        lblJudul.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
        lblJudul.ForeColor = OranyeMuda;
        lblJudul.BackColor = Color.Transparent;
        lblJudul.UseMnemonic = false;
        lblJudul.AutoEllipsis = true;
        lblJudul.TextAlign = ContentAlignment.MiddleLeft;
        lblJudul.Location = new Point(kolomKiri + 2, 52);
        lblJudul.Size = new Size(lebarKolom - 2, 22);
        lblJudul.Anchor = AnchorStyles.Top | AnchorStyles.Left;

        Panel garis = new Panel();
        garis.Name = "pnlGarisHeader";
        garis.BackColor = Aksen;
        garis.Size = new Size(lebar, 2);
        garis.Location = new Point(0, TINGGI_HEADER - 2);
        garis.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        pnl.Controls.Add(garis);
        pnl.Controls.Add(unsia);
        pnl.Controls.Add(hero);
    }

    // Strip judul untuk form anak: tanpa logo, hanya judul tab Bold 16pt + jam kecil.
    public static void PasangStripJudul(Panel pnl, PictureBox picLogo, Label lblInstitusi, Label lblJudul, Label lblJam)
    {
        int lebar = pnl.Width > 200 ? pnl.Width : 1100;

        pnl.Height = TINGGI_STRIP;
        pnl.BackColor = Color.White;

        pnl.Controls.Remove(picLogo);
        pnl.Controls.Remove(lblInstitusi);
        picLogo.Dispose();
        lblInstitusi.Dispose();

        lblJudul.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblJudul.ForeColor = Primer;
        lblJudul.BackColor = Color.Transparent;
        lblJudul.UseMnemonic = false;
        lblJudul.TextAlign = ContentAlignment.MiddleLeft;
        lblJudul.Location = new Point(16, 10);
        lblJudul.Size = new Size(520, 28);
        lblJudul.Anchor = AnchorStyles.Top | AnchorStyles.Left;

        lblJam.Font = new Font("Segoe UI", 9.75F);
        lblJam.ForeColor = TeksPudar;
        lblJam.BackColor = Color.Transparent;
        lblJam.UseMnemonic = false;
        lblJam.TextAlign = ContentAlignment.MiddleRight;
        lblJam.Size = new Size(160, 20);
        lblJam.Location = new Point(lebar - 176, 14);
        lblJam.Anchor = AnchorStyles.Top | AnchorStyles.Right;

        Panel garis = new Panel();
        garis.Name = "pnlGarisStrip";
        garis.BackColor = Aksen;
        garis.Size = new Size(lebar, 2);
        garis.Location = new Point(0, TINGGI_STRIP - 2);
        garis.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        pnl.Controls.Add(garis);
    }

    // Sidebar biru FormMain: logo SpecPOS + nama aplikasi di atas, tombol nav datar di bawahnya.
    public static void PasangSidebar(Panel sidebar, PictureBox picLogo, Label lblMerek, params Button[] navs)
    {
        sidebar.BackColor = Primer;

        picLogo.Image = DataManager.LoadAssetImage("logo.png");
        picLogo.SizeMode = PictureBoxSizeMode.Zoom;

        lblMerek.Text = DataManager.NAMA_TOKO;
        lblMerek.ForeColor = Color.White;
        lblMerek.BackColor = Color.Transparent;
        lblMerek.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblMerek.TextAlign = ContentAlignment.MiddleCenter;
        lblMerek.UseMnemonic = false;

        foreach (Button nav in navs) GayaNav(nav);
    }

    private static void GayaNav(Button nav)
    {
        nav.Tag = TAG_NAV;
        nav.FlatStyle = FlatStyle.Flat;
        nav.UseVisualStyleBackColor = false;
        nav.BackColor = Color.Transparent;
        nav.ForeColor = Color.White;
        nav.TextAlign = ContentAlignment.MiddleLeft;
        nav.Padding = new Padding(20, 0, 0, 0);
        nav.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
        nav.FlatAppearance.BorderSize = 0;
        nav.FlatAppearance.MouseOverBackColor = BiruSedang;
        nav.FlatAppearance.MouseDownBackColor = Aksen;
        nav.Cursor = Cursors.Hand;
        nav.TabStop = false;
    }

    // Sidebar menandai tombol dengan Color.Transparent, jadi halaman non-aktif
    // kembali ke warna sidebar (#0D47A1) tanpa perlu warna khusus.
    public static void SetNavAktif(Button aktif, params Button[] semua)
    {
        foreach (Button nav in semua)
        {
            bool pilih = ReferenceEquals(nav, aktif);
            nav.BackColor = pilih ? Aksen : Color.Transparent;
        }
    }

    // Header putih FormMain: judul halaman biru di kiri, jam dan logo UNSIA kecil di kanan.
    public static void PasangHeaderPutih(Label lblJudul, Label lblJam, PictureBox picUnsia, Label lblInstitusi)
    {
        lblJudul.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblJudul.ForeColor = Primer;
        lblJudul.BackColor = Color.Transparent;
        lblJudul.TextAlign = ContentAlignment.MiddleLeft;
        lblJudul.UseMnemonic = false;
        lblJudul.AutoEllipsis = true;

        lblJam.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblJam.ForeColor = Primer;
        lblJam.BackColor = Color.Transparent;
        lblJam.TextAlign = ContentAlignment.MiddleRight;
        lblJam.UseMnemonic = false;

        picUnsia.Image = DataManager.LoadAssetImage("logo_unsia.png");
        picUnsia.SizeMode = PictureBoxSizeMode.Zoom;

        lblInstitusi.Font = new Font("Segoe UI", 6.75F, FontStyle.Bold);
        lblInstitusi.ForeColor = TeksPudar;
        lblInstitusi.BackColor = Color.Transparent;
        lblInstitusi.TextAlign = ContentAlignment.MiddleCenter;
        lblInstitusi.UseMnemonic = false;
        lblInstitusi.AutoEllipsis = true;
    }

    // Terapkan icon aplikasi ke semua jendela (title bar + taskbar).
    public static void PasangIkon(Form f)
    {
        try
        {
            if (_ikonAplikasi == null)
            {
                string path = DataManager.GetAssetPath("app.ico");
                if (File.Exists(path)) _ikonAplikasi = new Icon(path);
            }

            if (_ikonAplikasi != null) f.Icon = _ikonAplikasi;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Gagal memuat icon aplikasi: " + ex.Message);
        }
    }

    // Gaya seragam tombol, grid, dan group box pada satu form.
    public static void Warnai(Control induk)
    {
        foreach (Control ktrl in induk.Controls)
        {
            if (ktrl is Button tombol) WarnaiTombol(tombol);
            else if (ktrl is DataGridView grid) WarnaiGrid(grid);
            else if (ktrl is GroupBox grp) grp.ForeColor = Primer;

            if (ktrl.HasChildren) Warnai(ktrl);
        }
    }

    // Tombol destruktif -> oranye, tombol bantu -> ghost, sisanya -> biru primer.
    private static void WarnaiTombol(Button b)
    {
        if (b.Tag is string tag && tag == TAG_NAV) return;

        string teks = (b.Text ?? string.Empty).Trim().ToLowerInvariant();
        bool aksen = teks.StartsWith("batal") || teks.StartsWith("reset") || teks.StartsWith("hapus");
        bool bantu = teks.StartsWith("uang pas") || teks.StartsWith("refresh");

        b.FlatStyle = FlatStyle.Flat;
        b.UseVisualStyleBackColor = false;
        b.Cursor = Cursors.Hand;
        b.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);

        if (bantu)
        {
            b.BackColor = Color.White;
            b.ForeColor = Primer;
            b.FlatAppearance.BorderColor = Primer;
            b.FlatAppearance.BorderSize = 1;
        }
        else
        {
            b.BackColor = aksen ? Aksen : Primer;
            b.ForeColor = Color.White;
            b.FlatAppearance.BorderColor = aksen ? Aksen : Primer;
            b.FlatAppearance.BorderSize = 0;
        }
    }

    // Header biru, baris selang-seling lembut, seleksi biru dengan teks putih.
    private static void WarnaiGrid(DataGridView g)
    {
        g.EnableHeadersVisualStyles = false;
        g.BackgroundColor = Color.White;
        g.BorderStyle = BorderStyle.FixedSingle;
        g.GridColor = Color.FromArgb(224, 224, 224);

        g.ColumnHeadersDefaultCellStyle.BackColor = Primer;
        g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Primer;
        g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
        g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        g.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        g.ColumnHeadersHeight = 30;

        g.DefaultCellStyle.BackColor = Color.White;
        g.DefaultCellStyle.ForeColor = Teks;
        g.DefaultCellStyle.SelectionBackColor = Primer;
        g.DefaultCellStyle.SelectionForeColor = Color.White;

        g.AlternatingRowsDefaultCellStyle.BackColor = LatarLembut;
        g.AlternatingRowsDefaultCellStyle.SelectionBackColor = Primer;
        g.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.White;

        g.RowHeadersDefaultCellStyle.SelectionBackColor = Primer;
        g.RowHeadersDefaultCellStyle.SelectionForeColor = Color.White;
    }
}
