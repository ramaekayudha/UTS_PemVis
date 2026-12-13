namespace RAF_Projects.Forms;

partial class FormMain
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.MenuStrip menuUtama;
    private System.Windows.Forms.ToolStripMenuItem mnuFile;
    private System.Windows.Forms.ToolStripMenuItem mnuLogout;
    private System.Windows.Forms.ToolStripSeparator mnuPemisahFile;
    private System.Windows.Forms.ToolStripMenuItem mnuKeluar;
    private System.Windows.Forms.ToolStripMenuItem mnuMaster;
    private System.Windows.Forms.ToolStripMenuItem mnuBarang;
    private System.Windows.Forms.ToolStripMenuItem mnuKategori;
    private System.Windows.Forms.ToolStripMenuItem mnuTransaksiMenu;
    private System.Windows.Forms.ToolStripMenuItem mnuTransaksiBaru;
    private System.Windows.Forms.ToolStripMenuItem mnuRiwayat;
    private System.Windows.Forms.ToolStripMenuItem mnuLaporan;
    private System.Windows.Forms.ToolStripMenuItem mnuLaporanHarian;
    private System.Windows.Forms.ToolStripMenuItem mnuLaporanBulanan;
    private System.Windows.Forms.ToolStripMenuItem mnuBantuan;
    private System.Windows.Forms.ToolStripMenuItem mnuPanduan;
    private System.Windows.Forms.ToolStripMenuItem mnuTentang;

    private System.Windows.Forms.Panel pnlSidebar;
    private System.Windows.Forms.TableLayoutPanel tlpSidebar;
    private System.Windows.Forms.PictureBox picSidebar;
    private System.Windows.Forms.Label lblBrand;
    private System.Windows.Forms.Panel pnlGarisNav;
    private System.Windows.Forms.Button btnNavDashboard;
    private System.Windows.Forms.Button btnNavTransaksi;
    private System.Windows.Forms.Button btnNavMaster;
    private System.Windows.Forms.Button btnNavRiwayat;

    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.Label lblFormTitle;
    private System.Windows.Forms.TableLayoutPanel tlpHeader;
    private System.Windows.Forms.Label lblJam;
    private System.Windows.Forms.PictureBox picUnsia;
    private System.Windows.Forms.Label lblInstitusi;

    private System.Windows.Forms.Panel pnlContent;
    private System.Windows.Forms.StatusStrip statusUtama;
    private System.Windows.Forms.ToolStripStatusLabel lblStatusSiap;
    private System.Windows.Forms.ToolStripStatusLabel lblStatusUser;
    private System.Windows.Forms.ToolStripStatusLabel lblStatusVersi;
    private System.Windows.Forms.Timer tmrJam;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.menuUtama = new System.Windows.Forms.MenuStrip();
        this.mnuFile = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuLogout = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuPemisahFile = new System.Windows.Forms.ToolStripSeparator();
        this.mnuKeluar = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuMaster = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuBarang = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuKategori = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuTransaksiMenu = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuTransaksiBaru = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuRiwayat = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuLaporan = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuLaporanHarian = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuLaporanBulanan = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuBantuan = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuPanduan = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuTentang = new System.Windows.Forms.ToolStripMenuItem();
        this.pnlSidebar = new System.Windows.Forms.Panel();
        this.tlpSidebar = new System.Windows.Forms.TableLayoutPanel();
        this.picSidebar = new System.Windows.Forms.PictureBox();
        this.lblBrand = new System.Windows.Forms.Label();
        this.pnlGarisNav = new System.Windows.Forms.Panel();
        this.btnNavDashboard = new System.Windows.Forms.Button();
        this.btnNavTransaksi = new System.Windows.Forms.Button();
        this.btnNavMaster = new System.Windows.Forms.Button();
        this.btnNavRiwayat = new System.Windows.Forms.Button();
        this.pnlHeader = new System.Windows.Forms.Panel();
        this.lblFormTitle = new System.Windows.Forms.Label();
        this.tlpHeader = new System.Windows.Forms.TableLayoutPanel();
        this.lblJam = new System.Windows.Forms.Label();
        this.picUnsia = new System.Windows.Forms.PictureBox();
        this.lblInstitusi = new System.Windows.Forms.Label();
        this.pnlContent = new System.Windows.Forms.Panel();
        this.statusUtama = new System.Windows.Forms.StatusStrip();
        this.lblStatusSiap = new System.Windows.Forms.ToolStripStatusLabel();
        this.lblStatusUser = new System.Windows.Forms.ToolStripStatusLabel();
        this.lblStatusVersi = new System.Windows.Forms.ToolStripStatusLabel();
        this.tmrJam = new System.Windows.Forms.Timer(this.components);
        this.menuUtama.SuspendLayout();
        this.pnlSidebar.SuspendLayout();
        this.tlpSidebar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.picSidebar)).BeginInit();
        this.pnlHeader.SuspendLayout();
        this.tlpHeader.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.picUnsia)).BeginInit();
        this.statusUtama.SuspendLayout();
        this.SuspendLayout();
        //
        // menuUtama
        //
        this.menuUtama.BackColor = System.Drawing.Color.White;
        this.menuUtama.ForeColor = System.Drawing.Color.Black;
        this.menuUtama.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuFile, this.mnuMaster, this.mnuTransaksiMenu, this.mnuLaporan, this.mnuBantuan});
        this.menuUtama.Name = "menuUtama";
        this.menuUtama.Padding = new System.Windows.Forms.Padding(10, 4, 0, 4);
        this.menuUtama.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;
        this.menuUtama.Size = new System.Drawing.Size(1200, 26);
        //
        // mnuFile
        //
        this.mnuFile.BackColor = System.Drawing.Color.White;
        this.mnuFile.Name = "mnuFile";
        this.mnuFile.Text = "&File";
        this.mnuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuLogout, this.mnuPemisahFile, this.mnuKeluar});
        //
        // mnuLogout
        //
        this.mnuLogout.Name = "mnuLogout";
        this.mnuLogout.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.L;
        this.mnuLogout.Text = "Logout";
        this.mnuLogout.Click += new System.EventHandler(this.mnuLogout_Click);
        //
        // mnuPemisahFile
        //
        this.mnuPemisahFile.Name = "mnuPemisahFile";
        //
        // mnuKeluar
        //
        this.mnuKeluar.Name = "mnuKeluar";
        this.mnuKeluar.ShortcutKeys = System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4;
        this.mnuKeluar.Text = "Keluar";
        this.mnuKeluar.Click += new System.EventHandler(this.mnuKeluar_Click);
        //
        // mnuMaster
        //
        this.mnuMaster.BackColor = System.Drawing.Color.White;
        this.mnuMaster.Name = "mnuMaster";
        this.mnuMaster.Text = "&Master";
        this.mnuMaster.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuBarang, this.mnuKategori});
        //
        // mnuBarang
        //
        this.mnuBarang.Name = "mnuBarang";
        this.mnuBarang.Text = "Master Barang";
        this.mnuBarang.Click += new System.EventHandler(this.mnuBarang_Click);
        //
        // mnuKategori
        //
        this.mnuKategori.Name = "mnuKategori";
        this.mnuKategori.Text = "Statistik Kategori";
        this.mnuKategori.Click += new System.EventHandler(this.mnuKategori_Click);
        //
        // mnuTransaksiMenu
        //
        this.mnuTransaksiMenu.BackColor = System.Drawing.Color.White;
        this.mnuTransaksiMenu.Name = "mnuTransaksiMenu";
        this.mnuTransaksiMenu.Text = "&Transaksi";
        this.mnuTransaksiMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuTransaksiBaru, this.mnuRiwayat});
        //
        // mnuTransaksiBaru
        //
        this.mnuTransaksiBaru.Name = "mnuTransaksiBaru";
        this.mnuTransaksiBaru.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N;
        this.mnuTransaksiBaru.Text = "Transaksi Baru";
        this.mnuTransaksiBaru.Click += new System.EventHandler(this.mnuTransaksiBaru_Click);
        //
        // mnuRiwayat
        //
        this.mnuRiwayat.Name = "mnuRiwayat";
        this.mnuRiwayat.Text = "Riwayat Transaksi";
        this.mnuRiwayat.Click += new System.EventHandler(this.mnuRiwayat_Click);
        //
        // mnuLaporan
        //
        this.mnuLaporan.BackColor = System.Drawing.Color.White;
        this.mnuLaporan.Name = "mnuLaporan";
        this.mnuLaporan.Text = "&Laporan";
        this.mnuLaporan.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuLaporanHarian, this.mnuLaporanBulanan});
        //
        // mnuLaporanHarian
        //
        this.mnuLaporanHarian.Name = "mnuLaporanHarian";
        this.mnuLaporanHarian.Text = "Laporan Harian";
        this.mnuLaporanHarian.Click += new System.EventHandler(this.mnuLaporanHarian_Click);
        //
        // mnuLaporanBulanan
        //
        this.mnuLaporanBulanan.Name = "mnuLaporanBulanan";
        this.mnuLaporanBulanan.Text = "Laporan Bulanan";
        this.mnuLaporanBulanan.Click += new System.EventHandler(this.mnuLaporanBulanan_Click);
        //
        // mnuBantuan
        //
        this.mnuBantuan.BackColor = System.Drawing.Color.White;
        this.mnuBantuan.Name = "mnuBantuan";
        this.mnuBantuan.Text = "&Bantuan";
        this.mnuBantuan.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuPanduan, this.mnuTentang});
        //
        // mnuPanduan
        //
        this.mnuPanduan.Name = "mnuPanduan";
        this.mnuPanduan.Text = "Panduan Penggunaan";
        this.mnuPanduan.Click += new System.EventHandler(this.mnuPanduan_Click);
        //
        // mnuTentang
        //
        this.mnuTentang.Name = "mnuTentang";
        this.mnuTentang.Text = "Tentang Aplikasi";
        this.mnuTentang.Click += new System.EventHandler(this.mnuTentang_Click);
        //
        // pnlSidebar
        //
        this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
        this.pnlSidebar.Controls.Add(this.tlpSidebar);
        this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
        this.pnlSidebar.Name = "pnlSidebar";
        this.pnlSidebar.Size = new System.Drawing.Size(220, 700);
        //
        // tlpSidebar
        //
        this.tlpSidebar.ColumnCount = 1;
        this.tlpSidebar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpSidebar.Controls.Add(this.picSidebar, 0, 0);
        this.tlpSidebar.Controls.Add(this.lblBrand, 0, 1);
        this.tlpSidebar.Controls.Add(this.pnlGarisNav, 0, 2);
        this.tlpSidebar.Controls.Add(this.btnNavDashboard, 0, 3);
        this.tlpSidebar.Controls.Add(this.btnNavTransaksi, 0, 4);
        this.tlpSidebar.Controls.Add(this.btnNavMaster, 0, 5);
        this.tlpSidebar.Controls.Add(this.btnNavRiwayat, 0, 6);
        this.tlpSidebar.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpSidebar.Name = "tlpSidebar";
        this.tlpSidebar.RowCount = 8;
        this.tlpSidebar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72F));
        this.tlpSidebar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
        this.tlpSidebar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 16F));
        this.tlpSidebar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
        this.tlpSidebar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
        this.tlpSidebar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
        this.tlpSidebar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
        this.tlpSidebar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        //
        // picSidebar
        //
        this.picSidebar.Dock = System.Windows.Forms.DockStyle.Fill;
        this.picSidebar.Margin = new System.Windows.Forms.Padding(14, 6, 14, 6);
        this.picSidebar.Name = "picSidebar";
        this.picSidebar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.picSidebar.TabStop = false;
        //
        // lblBrand
        //
        this.lblBrand.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblBrand.Name = "lblBrand";
        this.lblBrand.Text = "RAF Projects";
        this.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        //
        // pnlGarisNav
        //
        this.pnlGarisNav.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.pnlGarisNav.BackColor = System.Drawing.Color.FromArgb(255, 111, 0);
        this.pnlGarisNav.Margin = new System.Windows.Forms.Padding(18, 7, 18, 7);
        this.pnlGarisNav.Name = "pnlGarisNav";
        this.pnlGarisNav.Size = new System.Drawing.Size(184, 2);
        //
        // btnNavDashboard
        //
        this.btnNavDashboard.Dock = System.Windows.Forms.DockStyle.Fill;
        this.btnNavDashboard.Name = "btnNavDashboard";
        this.btnNavDashboard.Text = "\U0001F4CA Dashboard";
        this.btnNavDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.btnNavDashboard.Click += new System.EventHandler(this.btnNavDashboard_Click);
        //
        // btnNavTransaksi
        //
        this.btnNavTransaksi.Dock = System.Windows.Forms.DockStyle.Fill;
        this.btnNavTransaksi.Name = "btnNavTransaksi";
        this.btnNavTransaksi.Text = "\U0001F6D2 Transaksi";
        this.btnNavTransaksi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.btnNavTransaksi.Click += new System.EventHandler(this.btnNavTransaksi_Click);
        //
        // btnNavMaster
        //
        this.btnNavMaster.Dock = System.Windows.Forms.DockStyle.Fill;
        this.btnNavMaster.Name = "btnNavMaster";
        this.btnNavMaster.Text = "\U0001F4E6 Master Barang";
        this.btnNavMaster.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.btnNavMaster.Click += new System.EventHandler(this.btnNavMaster_Click);
        //
        // btnNavRiwayat
        //
        this.btnNavRiwayat.Dock = System.Windows.Forms.DockStyle.Fill;
        this.btnNavRiwayat.Name = "btnNavRiwayat";
        this.btnNavRiwayat.Text = "\U0001F4DC Riwayat";
        this.btnNavRiwayat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.btnNavRiwayat.Click += new System.EventHandler(this.btnNavRiwayat_Click);
        //
        // pnlHeader
        //
        this.pnlHeader.BackColor = System.Drawing.Color.White;
        this.pnlHeader.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.pnlHeader.Controls.Add(this.tlpHeader);
        this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlHeader.Name = "pnlHeader";
        this.pnlHeader.Padding = new System.Windows.Forms.Padding(16, 0, 12, 0);
        this.pnlHeader.Size = new System.Drawing.Size(980, 60);
        //
        // lblFormTitle
        //
        this.lblFormTitle.AutoSize = false;
        this.lblFormTitle.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
        this.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
        this.lblFormTitle.Name = "lblFormTitle";
        this.lblFormTitle.Text = "Dashboard";
        this.lblFormTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // tlpHeader
        //
        // Header putih memakai satu baris TableLayoutPanel agar judul, jam,
        // logo UNSIA, dan nama institusi seluruhnya terpusat vertikal.
        this.tlpHeader.ColumnCount = 4;
        this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 285F));
        this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 56F));
        this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
        this.tlpHeader.Controls.Add(this.lblFormTitle, 0, 0);
        this.tlpHeader.Controls.Add(this.lblJam, 1, 0);
        this.tlpHeader.Controls.Add(this.picUnsia, 2, 0);
        this.tlpHeader.Controls.Add(this.lblInstitusi, 3, 0);
        this.tlpHeader.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpHeader.Location = new System.Drawing.Point(16, 0);
        this.tlpHeader.Margin = new System.Windows.Forms.Padding(0);
        this.tlpHeader.Name = "tlpHeader";
        this.tlpHeader.RowCount = 1;
        this.tlpHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpHeader.Size = new System.Drawing.Size(952, 58);
        //
        // lblJam
        //
        this.lblJam.Anchor = System.Windows.Forms.AnchorStyles.None;
        this.lblJam.AutoSize = false;
        this.lblJam.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblJam.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        this.lblJam.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
        this.lblJam.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
        this.lblJam.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
        this.lblJam.Name = "lblJam";
        this.lblJam.Text = "jam";
        //
        // picUnsia
        //
        this.picUnsia.Anchor = System.Windows.Forms.AnchorStyles.None;
        this.picUnsia.Dock = System.Windows.Forms.DockStyle.Fill;
        this.picUnsia.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
        this.picUnsia.Name = "picUnsia";
        this.picUnsia.Size = new System.Drawing.Size(45, 45);
        this.picUnsia.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.picUnsia.TabStop = false;
        //
        // lblInstitusi
        //
        this.lblInstitusi.Anchor = System.Windows.Forms.AnchorStyles.None;
        this.lblInstitusi.AutoSize = false;
        this.lblInstitusi.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblInstitusi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        this.lblInstitusi.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
        this.lblInstitusi.ForeColor = System.Drawing.Color.FromArgb(97, 97, 97);
        this.lblInstitusi.Margin = new System.Windows.Forms.Padding(0);
        this.lblInstitusi.Name = "lblInstitusi";
        this.lblInstitusi.Text = "UNIVERSITAS SIBER ASIA";
        //
        // pnlContent
        //
        this.pnlContent.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
        this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlContent.Name = "pnlContent";
        //
        // statusUtama
        //
        this.statusUtama.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
        this.statusUtama.ForeColor = System.Drawing.Color.White;
        this.statusUtama.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatusSiap, this.lblStatusUser, this.lblStatusVersi});
        this.statusUtama.Name = "statusUtama";
        this.statusUtama.Size = new System.Drawing.Size(1200, 24);
        //
        // lblStatusSiap
        //
        this.lblStatusSiap.Name = "lblStatusSiap";
        this.lblStatusSiap.Spring = true;
        this.lblStatusSiap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblStatusSiap.Text = "Siap";
        //
        // lblStatusUser
        //
        this.lblStatusUser.Name = "lblStatusUser";
        this.lblStatusUser.Text = "User: Admin";
        //
        // lblStatusVersi
        //
        this.lblStatusVersi.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
        this.lblStatusVersi.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
        this.lblStatusVersi.Name = "lblStatusVersi";
        this.lblStatusVersi.Text = "v1.0.0";
        //
        // tmrJam
        //
        this.tmrJam.Interval = 1000;
        this.tmrJam.Tick += new System.EventHandler(this.tmrJam_Tick);
        //
        // FormMain
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
        this.ClientSize = new System.Drawing.Size(1200, 760);
        this.Controls.Add(this.pnlContent);
        this.Controls.Add(this.pnlHeader);
        this.Controls.Add(this.pnlSidebar);
        this.Controls.Add(this.statusUtama);
        this.Controls.Add(this.menuUtama);
        this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
        this.MainMenuStrip = this.menuUtama;
        this.MinimumSize = new System.Drawing.Size(1024, 640);
        this.Name = "FormMain";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "RAF Projects — Point of Sale Spesialis Komputer & Spesifikasi";
        this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
        this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormMain_FormClosing);
        this.Load += new System.EventHandler(this.FormMain_Load);
        this.menuUtama.ResumeLayout(false);
        this.menuUtama.PerformLayout();
        this.tlpSidebar.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.picSidebar)).EndInit();
        this.pnlSidebar.ResumeLayout(false);
        this.pnlHeader.ResumeLayout(false);
        this.pnlHeader.PerformLayout();
        this.tlpHeader.ResumeLayout(false);
        this.tlpHeader.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.picUnsia)).EndInit();
        this.statusUtama.ResumeLayout(false);
        this.statusUtama.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
