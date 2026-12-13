using System.Drawing;
using System.IO;
using System.Windows.Forms;
using RAF_Projects.Models;

namespace RAF_Projects.Helpers;

// Pusat tema visual RAF Projects: header hero, strip judul tab, warna tombol,
// gaya DataGridView, dan icon aplikasi. Dipanggil dari Form_*Load tiap form.
public static class ThemeHelper
{
    // Palet design system RAF Projects.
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

    // Header utama: logo aplikasi sebagai hero di kiri, jam + identitas kampus di kanan.
    // Seluruh isi header ditata dengan TableLayoutPanel sehingga tinggi setiap label
    // mengikuti tinggi font (tidak ada teks yang terpotong / clipping) dan lebar kolom
    // otomatis menyesuaikan ukuran jendela.
    public static void PasangHeader(Panel pnl, PictureBox picLogo, Label lblInstitusi, Label lblJudul, Label lblJam)
    {
        pnl.Height = TINGGI_HEADER;
        pnl.BackColor = Primer;

        // Buang kontrol dinamis dari pemanggilan sebelumnya (form dimuat ulang).
        for (int i = pnl.Controls.Count - 1; i >= 0; i--)
        {
            Control lama = pnl.Controls[i];
            if (lama.Name == "tlpHeader" || lama.Name == "picLogoUnsiaHeader" || lama.Name == "lblHero")
            {
                pnl.Controls.RemoveAt(i);
                lama.Dispose();
            }
        }

        picLogo.Image = DataManager.LoadAssetImage("logo.png");
        picLogo.SizeMode = PictureBoxSizeMode.Zoom;
        picLogo.Dock = DockStyle.Fill;
        picLogo.TabStop = false;

        // Logo institusi diperbesar supaya identitas kampus terlihat jelas.
        PictureBox unsia = new PictureBox();
        unsia.Name = "picLogoUnsiaHeader";
        unsia.Image = DataManager.LoadAssetImage("logo_unsia.png");
        unsia.SizeMode = PictureBoxSizeMode.Zoom;
        unsia.Dock = DockStyle.Fill;
        unsia.TabStop = false;

        Label hero = new Label();
        hero.Name = "lblHero";
        hero.Text = DataManager.NAMA_TOKO;
        hero.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
        hero.ForeColor = Color.White;
        hero.BackColor = Color.Transparent;
        hero.UseMnemonic = false;
        hero.AutoEllipsis = true;
        hero.TextAlign = ContentAlignment.MiddleLeft;
        hero.Dock = DockStyle.Fill;

        // Sub-judul (mis. "Tentang Aplikasi") mendapat baris tersendiri di bawah merek,
        // sehingga tinggi font 11.25 pt tidak pernah tersentuh garis aksen header.
        lblJudul.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
        lblJudul.ForeColor = OranyeMuda;
        lblJudul.BackColor = Color.Transparent;
        lblJudul.UseMnemonic = false;
        lblJudul.AutoEllipsis = true;
        lblJudul.TextAlign = ContentAlignment.MiddleLeft;
        lblJudul.Dock = DockStyle.Fill;

        lblJam.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        lblJam.ForeColor = Color.White;
        lblJam.BackColor = Color.Transparent;
        lblJam.UseMnemonic = false;
        lblJam.AutoEllipsis = true;
        lblJam.TextAlign = ContentAlignment.MiddleRight;
        lblJam.Dock = DockStyle.Fill;

        lblInstitusi.Font = new Font("Segoe UI", 6.5F, FontStyle.Bold);
        lblInstitusi.ForeColor = BiruMuda;
        lblInstitusi.BackColor = Color.Transparent;
        lblInstitusi.UseMnemonic = false;
        lblInstitusi.AutoEllipsis = true;
        lblInstitusi.TextAlign = ContentAlignment.MiddleRight;
        lblInstitusi.Dock = DockStyle.Fill;

        // Kolom kiri: merek di baris atas, sub-judul di baris bawah.
        TableLayoutPanel kolomKiri = new TableLayoutPanel();
        kolomKiri.ColumnCount = 1;
        kolomKiri.RowCount = 2;
        kolomKiri.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        kolomKiri.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        kolomKiri.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        kolomKiri.Controls.Add(hero, 0, 0);
        kolomKiri.Controls.Add(lblJudul, 0, 1);
        kolomKiri.Dock = DockStyle.Fill;
        kolomKiri.Margin = new Padding(0);
        kolomKiri.Padding = new Padding(0);

        // Kolom kanan: jam di baris atas, nama institusi di baris bawah.
        TableLayoutPanel kolomKanan = new TableLayoutPanel();
        kolomKanan.ColumnCount = 1;
        kolomKanan.RowCount = 2;
        kolomKanan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        kolomKanan.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        kolomKanan.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        kolomKanan.Controls.Add(lblJam, 0, 0);
        kolomKanan.Controls.Add(lblInstitusi, 0, 1);
        kolomKanan.Dock = DockStyle.Fill;
        kolomKanan.Margin = new Padding(0);
        kolomKanan.Padding = new Padding(0);

        int lebar = pnl.Width > 200 ? pnl.Width : 640;
        int lebarBlokKanan = lebar >= 900 ? 260 : (lebar >= 560 ? 210 : 160);

        TableLayoutPanel tlp = new TableLayoutPanel();
        tlp.Name = "tlpHeader";
        tlp.ColumnCount = 4;
        tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 62F));
        tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, lebarBlokKanan));
        tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 60F));
        tlp.RowCount = 1;
        tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlp.Controls.Add(picLogo, 0, 0);
        tlp.Controls.Add(kolomKiri, 1, 0);
        tlp.Controls.Add(kolomKanan, 2, 0);
        tlp.Controls.Add(unsia, 3, 0);
        tlp.Dock = DockStyle.Fill;
        tlp.Margin = new Padding(0);
        tlp.Padding = new Padding(14, 6, 14, 8);

        // Garis aksen menempel di dasar header, ditambahkan terakhir agar tidak menutupi isi.
        Panel garis = new Panel();
        garis.Name = "pnlGarisHeader";
        garis.BackColor = Aksen;
        garis.Dock = DockStyle.Bottom;
        garis.Height = 2;

        pnl.Controls.Add(tlp);
        pnl.Controls.Add(garis);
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

    // Sidebar biru FormMain: logo aplikasi + nama aplikasi di atas, tombol nav datar di bawahnya.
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
