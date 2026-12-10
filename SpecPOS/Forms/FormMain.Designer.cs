namespace SpecPOS.Forms;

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
    private System.Windows.Forms.ToolStrip toolUtama;
    private System.Windows.Forms.ToolStripButton tsbBarang;
    private System.Windows.Forms.ToolStripButton tsbTransaksi;
    private System.Windows.Forms.ToolStripButton tsbRiwayat;
    private System.Windows.Forms.ToolStripSeparator tsbPemisah;
    private System.Windows.Forms.ToolStripButton tsbKeluar;
    private System.Windows.Forms.StatusStrip statusUtama;
    private System.Windows.Forms.ToolStripStatusLabel lblStatusSiap;
    private System.Windows.Forms.ToolStripStatusLabel lblStatusUser;
    private System.Windows.Forms.ToolStripStatusLabel lblStatusVersi;
    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.PictureBox picLogo;
    private System.Windows.Forms.Label lblInstitusi;
    private System.Windows.Forms.Label lblJudul;
    private System.Windows.Forms.Label lblJam;
    private System.Windows.Forms.TabControl tabMain;
    private System.Windows.Forms.TabPage tabDashboard;
    private System.Windows.Forms.TabPage tabTransaksi;
    private System.Windows.Forms.TabPage tabMaster;
    private System.Windows.Forms.TabPage tabRiwayat;
    private System.Windows.Forms.GroupBox grpRingkasan;
    private System.Windows.Forms.ListBox lstRingkasan;
    private System.Windows.Forms.GroupBox grpIndikator;
    private System.Windows.Forms.Label lblJudulSku;
    private System.Windows.Forms.ProgressBar prgSku;
    private System.Windows.Forms.Label lblJudulSerial;
    private System.Windows.Forms.ProgressBar prgSerial;
    private System.Windows.Forms.PictureBox picLogoDashboard;
    private System.Windows.Forms.Label lblSambutan;
    private System.Windows.Forms.Label lblCatatan;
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
        this.toolUtama = new System.Windows.Forms.ToolStrip();
        this.tsbBarang = new System.Windows.Forms.ToolStripButton();
        this.tsbTransaksi = new System.Windows.Forms.ToolStripButton();
        this.tsbRiwayat = new System.Windows.Forms.ToolStripButton();
        this.tsbPemisah = new System.Windows.Forms.ToolStripSeparator();
        this.tsbKeluar = new System.Windows.Forms.ToolStripButton();
        this.statusUtama = new System.Windows.Forms.StatusStrip();
        this.lblStatusSiap = new System.Windows.Forms.ToolStripStatusLabel();
        this.lblStatusUser = new System.Windows.Forms.ToolStripStatusLabel();
        this.lblStatusVersi = new System.Windows.Forms.ToolStripStatusLabel();
        this.pnlHeader = new System.Windows.Forms.Panel();
        this.picLogo = new System.Windows.Forms.PictureBox();
        this.lblInstitusi = new System.Windows.Forms.Label();
        this.lblJudul = new System.Windows.Forms.Label();
        this.lblJam = new System.Windows.Forms.Label();
        this.tabMain = new System.Windows.Forms.TabControl();
        this.tabDashboard = new System.Windows.Forms.TabPage();
        this.grpRingkasan = new System.Windows.Forms.GroupBox();
        this.lstRingkasan = new System.Windows.Forms.ListBox();
        this.grpIndikator = new System.Windows.Forms.GroupBox();
        this.lblJudulSku = new System.Windows.Forms.Label();
        this.prgSku = new System.Windows.Forms.ProgressBar();
        this.lblJudulSerial = new System.Windows.Forms.Label();
        this.prgSerial = new System.Windows.Forms.ProgressBar();
        this.picLogoDashboard = new System.Windows.Forms.PictureBox();
        this.lblSambutan = new System.Windows.Forms.Label();
        this.lblCatatan = new System.Windows.Forms.Label();
        this.tabTransaksi = new System.Windows.Forms.TabPage();
        this.tabMaster = new System.Windows.Forms.TabPage();
        this.tabRiwayat = new System.Windows.Forms.TabPage();
        this.tmrJam = new System.Windows.Forms.Timer(this.components);
        this.menuUtama.SuspendLayout();
        this.toolUtama.SuspendLayout();
        this.statusUtama.SuspendLayout();
        this.pnlHeader.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
        this.tabMain.SuspendLayout();
        this.tabDashboard.SuspendLayout();
        this.grpRingkasan.SuspendLayout();
        this.grpIndikator.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.picLogoDashboard)).BeginInit();
        this.SuspendLayout();
        //
        // menuUtama
        //
        this.menuUtama.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuFile, this.mnuMaster, this.mnuTransaksiMenu, this.mnuLaporan, this.mnuBantuan});
        this.menuUtama.Location = new System.Drawing.Point(0, 0);
        this.menuUtama.Name = "menuUtama";
        this.menuUtama.Size = new System.Drawing.Size(1100, 28);
        this.menuUtama.TabIndex = 0;
        //
        // mnuFile
        //
        this.mnuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuLogout, this.mnuPemisahFile, this.mnuKeluar});
        this.mnuFile.Name = "mnuFile";
        this.mnuFile.Text = "&File";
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
        this.mnuMaster.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuBarang, this.mnuKategori});
        this.mnuMaster.Name = "mnuMaster";
        this.mnuMaster.Text = "&Master";
        //
        // mnuBarang
        //
        this.mnuBarang.Name = "mnuBarang";
        this.mnuBarang.Text = "Barang";
        this.mnuBarang.Click += new System.EventHandler(this.mnuBarang_Click);
        //
        // mnuKategori
        //
        this.mnuKategori.Name = "mnuKategori";
        this.mnuKategori.Text = "Kategori";
        this.mnuKategori.Click += new System.EventHandler(this.mnuKategori_Click);
        //
        // mnuTransaksiMenu
        //
        this.mnuTransaksiMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuTransaksiBaru, this.mnuRiwayat});
        this.mnuTransaksiMenu.Name = "mnuTransaksiMenu";
        this.mnuTransaksiMenu.Text = "&Transaksi";
        //
        // mnuTransaksiBaru
        //
        this.mnuTransaksiBaru.Name = "mnuTransaksiBaru";
        this.mnuTransaksiBaru.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N;
        this.mnuTransaksiBaru.Text = "Baru";
        this.mnuTransaksiBaru.Click += new System.EventHandler(this.mnuTransaksiBaru_Click);
        //
        // mnuRiwayat
        //
        this.mnuRiwayat.Name = "mnuRiwayat";
        this.mnuRiwayat.Text = "Riwayat";
        this.mnuRiwayat.Click += new System.EventHandler(this.mnuRiwayat_Click);
        //
        // mnuLaporan
        //
        this.mnuLaporan.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuLaporanHarian, this.mnuLaporanBulanan});
        this.mnuLaporan.Name = "mnuLaporan";
        this.mnuLaporan.Text = "&Laporan";
        //
        // mnuLaporanHarian
        //
        this.mnuLaporanHarian.Name = "mnuLaporanHarian";
        this.mnuLaporanHarian.Text = "Harian";
        this.mnuLaporanHarian.Click += new System.EventHandler(this.mnuLaporanHarian_Click);
        //
        // mnuLaporanBulanan
        //
        this.mnuLaporanBulanan.Name = "mnuLaporanBulanan";
        this.mnuLaporanBulanan.Text = "Bulanan";
        this.mnuLaporanBulanan.Click += new System.EventHandler(this.mnuLaporanBulanan_Click);
        //
        // mnuBantuan
        //
        this.mnuBantuan.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuPanduan, this.mnuTentang});
        this.mnuBantuan.Name = "mnuBantuan";
        this.mnuBantuan.Text = "&Bantuan";
        //
        // mnuPanduan
        //
        this.mnuPanduan.Name = "mnuPanduan";
        this.mnuPanduan.Text = "Panduan";
        this.mnuPanduan.Click += new System.EventHandler(this.mnuPanduan_Click);
        //
        // mnuTentang
        //
        this.mnuTentang.Name = "mnuTentang";
        this.mnuTentang.Text = "Tentang";
        this.mnuTentang.Click += new System.EventHandler(this.mnuTentang_Click);
        //
        // toolUtama
        //
        this.toolUtama.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbBarang, this.tsbTransaksi, this.tsbRiwayat, this.tsbPemisah, this.tsbKeluar});
        this.toolUtama.Location = new System.Drawing.Point(0, 28);
        this.toolUtama.Name = "toolUtama";
        this.toolUtama.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
        this.toolUtama.Size = new System.Drawing.Size(1100, 27);
        this.toolUtama.TabIndex = 1;
        //
        // tsbBarang
        //
        this.tsbBarang.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
        this.tsbBarang.Name = "tsbBarang";
        this.tsbBarang.Text = "Barang Baru";
        this.tsbBarang.Click += new System.EventHandler(this.tsbBarang_Click);
        //
        // tsbTransaksi
        //
        this.tsbTransaksi.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
        this.tsbTransaksi.Name = "tsbTransaksi";
        this.tsbTransaksi.Text = "Transaksi Baru";
        this.tsbTransaksi.Click += new System.EventHandler(this.tsbTransaksi_Click);
        //
        // tsbRiwayat
        //
        this.tsbRiwayat.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
        this.tsbRiwayat.Name = "tsbRiwayat";
        this.tsbRiwayat.Text = "Riwayat";
        this.tsbRiwayat.Click += new System.EventHandler(this.tsbRiwayat_Click);
        //
        // tsbPemisah
        //
        this.tsbPemisah.Name = "tsbPemisah";
        //
        // tsbKeluar
        //
        this.tsbKeluar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
        this.tsbKeluar.Name = "tsbKeluar";
        this.tsbKeluar.Text = "Keluar";
        this.tsbKeluar.Click += new System.EventHandler(this.tsbKeluar_Click);
        //
        // statusUtama
        //
        this.statusUtama.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatusSiap, this.lblStatusUser, this.lblStatusVersi});
        this.statusUtama.Location = new System.Drawing.Point(0, 678);
        this.statusUtama.Name = "statusUtama";
        this.statusUtama.Size = new System.Drawing.Size(1100, 22);
        //
        // lblStatusSiap
        //
        this.lblStatusSiap.Name = "lblStatusSiap";
        this.lblStatusSiap.Text = "Siap";
        //
        // lblStatusUser
        //
        this.lblStatusUser.Name = "lblStatusUser";
        this.lblStatusUser.Text = "User: Admin";
        //
        // lblStatusVersi
        //
        this.lblStatusVersi.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
        this.lblStatusVersi.Name = "lblStatusVersi";
        this.lblStatusVersi.Text = "v1.0.0";
        //
        // pnlHeader
        //
        this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
        this.pnlHeader.Controls.Add(this.picLogo);
        this.pnlHeader.Controls.Add(this.lblInstitusi);
        this.pnlHeader.Controls.Add(this.lblJudul);
        this.pnlHeader.Controls.Add(this.lblJam);
        this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlHeader.Location = new System.Drawing.Point(0, 55);
        this.pnlHeader.Name = "pnlHeader";
        this.pnlHeader.Size = new System.Drawing.Size(1100, 56);
        //
        // picLogo
        //
        this.picLogo.Location = new System.Drawing.Point(8, 8);
        this.picLogo.Name = "picLogo";
        this.picLogo.Size = new System.Drawing.Size(40, 40);
        this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.picLogo.TabStop = false;
        //
        // lblInstitusi
        //
        this.lblInstitusi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblInstitusi.ForeColor = System.Drawing.Color.White;
        this.lblInstitusi.Location = new System.Drawing.Point(56, 9);
        this.lblInstitusi.Name = "lblInstitusi";
        this.lblInstitusi.Size = new System.Drawing.Size(360, 18);
        this.lblInstitusi.Text = "UNIVERSITAS SIBER ASIA";
        //
        // lblJudul
        //
        this.lblJudul.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
        this.lblJudul.ForeColor = System.Drawing.Color.White;
        this.lblJudul.Location = new System.Drawing.Point(56, 27);
        this.lblJudul.Name = "lblJudul";
        this.lblJudul.Size = new System.Drawing.Size(480, 26);
        this.lblJudul.Text = "SpecPOS — POS Spesialis Komputer";
        //
        // lblJam
        //
        this.lblJam.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblJam.ForeColor = System.Drawing.Color.White;
        this.lblJam.Location = new System.Drawing.Point(500, 17);
        this.lblJam.Name = "lblJam";
        this.lblJam.Size = new System.Drawing.Size(584, 24);
        this.lblJam.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // tabMain
        //
        this.tabMain.Controls.Add(this.tabDashboard);
        this.tabMain.Controls.Add(this.tabTransaksi);
        this.tabMain.Controls.Add(this.tabMaster);
        this.tabMain.Controls.Add(this.tabRiwayat);
        this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tabMain.Location = new System.Drawing.Point(0, 111);
        this.tabMain.Name = "tabMain";
        this.tabMain.SelectedIndex = 0;
        this.tabMain.Size = new System.Drawing.Size(1100, 567);
        this.tabMain.TabIndex = 2;
        this.tabMain.SelectedIndexChanged += new System.EventHandler(this.tabMain_SelectedIndexChanged);
        //
        // tabDashboard
        //
        this.tabDashboard.Controls.Add(this.lblSambutan);
        this.tabDashboard.Controls.Add(this.grpRingkasan);
        this.tabDashboard.Controls.Add(this.grpIndikator);
        this.tabDashboard.Controls.Add(this.picLogoDashboard);
        this.tabDashboard.Controls.Add(this.lblCatatan);
        this.tabDashboard.Location = new System.Drawing.Point(4, 26);
        this.tabDashboard.Name = "tabDashboard";
        this.tabDashboard.Size = new System.Drawing.Size(1092, 537);
        this.tabDashboard.TabIndex = 0;
        this.tabDashboard.Text = "Dashboard";
        this.tabDashboard.UseVisualStyleBackColor = true;
        //
        // lblSambutan
        //
        this.lblSambutan.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
        this.lblSambutan.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
        this.lblSambutan.Location = new System.Drawing.Point(16, 12);
        this.lblSambutan.Name = "lblSambutan";
        this.lblSambutan.Size = new System.Drawing.Size(900, 34);
        this.lblSambutan.Text = "Selamat datang, Admin";
        //
        // grpRingkasan
        //
        this.grpRingkasan.Controls.Add(this.lstRingkasan);
        this.grpRingkasan.Location = new System.Drawing.Point(16, 54);
        this.grpRingkasan.Name = "grpRingkasan";
        this.grpRingkasan.Size = new System.Drawing.Size(620, 400);
        this.grpRingkasan.TabIndex = 1;
        this.grpRingkasan.TabStop = false;
        this.grpRingkasan.Text = "Ringkasan Penjualan";
        //
        // lstRingkasan
        //
        this.lstRingkasan.Font = new System.Drawing.Font("Consolas", 10.5F);
        this.lstRingkasan.IntegralHeight = false;
        this.lstRingkasan.ItemHeight = 18;
        this.lstRingkasan.Location = new System.Drawing.Point(16, 24);
        this.lstRingkasan.Name = "lstRingkasan";
        this.lstRingkasan.Size = new System.Drawing.Size(588, 360);
        this.lstRingkasan.TabIndex = 0;
        //
        // grpIndikator
        //
        this.grpIndikator.Controls.Add(this.lblJudulSku);
        this.grpIndikator.Controls.Add(this.prgSku);
        this.grpIndikator.Controls.Add(this.lblJudulSerial);
        this.grpIndikator.Controls.Add(this.prgSerial);
        this.grpIndikator.Location = new System.Drawing.Point(652, 54);
        this.grpIndikator.Name = "grpIndikator";
        this.grpIndikator.Size = new System.Drawing.Size(432, 160);
        this.grpIndikator.TabIndex = 2;
        this.grpIndikator.TabStop = false;
        this.grpIndikator.Text = "Indikator Katalog";
        //
        // lblJudulSku
        //
        this.lblJudulSku.Location = new System.Drawing.Point(16, 26);
        this.lblJudulSku.Name = "lblJudulSku";
        this.lblJudulSku.Size = new System.Drawing.Size(400, 20);
        this.lblJudulSku.Text = "SKU tersedia";
        //
        // prgSku
        //
        this.prgSku.Location = new System.Drawing.Point(16, 50);
        this.prgSku.Name = "prgSku";
        this.prgSku.Size = new System.Drawing.Size(400, 22);
        this.prgSku.TabIndex = 1;
        //
        // lblJudulSerial
        //
        this.lblJudulSerial.Location = new System.Drawing.Point(16, 86);
        this.lblJudulSerial.Name = "lblJudulSerial";
        this.lblJudulSerial.Size = new System.Drawing.Size(400, 20);
        this.lblJudulSerial.Text = "SKU dengan stok sinkron";
        //
        // prgSerial
        //
        this.prgSerial.Location = new System.Drawing.Point(16, 110);
        this.prgSerial.Name = "prgSerial";
        this.prgSerial.Size = new System.Drawing.Size(400, 22);
        this.prgSerial.TabIndex = 2;
        //
        // picLogoDashboard
        //
        this.picLogoDashboard.Location = new System.Drawing.Point(748, 230);
        this.picLogoDashboard.Name = "picLogoDashboard";
        this.picLogoDashboard.Size = new System.Drawing.Size(240, 200);
        this.picLogoDashboard.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.picLogoDashboard.TabStop = false;
        //
        // lblCatatan
        //
        this.lblCatatan.ForeColor = System.Drawing.Color.FromArgb(97, 97, 97);
        this.lblCatatan.Location = new System.Drawing.Point(16, 466);
        this.lblCatatan.Name = "lblCatatan";
        this.lblCatatan.Size = new System.Drawing.Size(1068, 40);
        this.lblCatatan.Text = "Pilih tab Transaksi untuk memulai penjualan.";
        //
        // tabTransaksi
        //
        this.tabTransaksi.Location = new System.Drawing.Point(4, 26);
        this.tabTransaksi.Name = "tabTransaksi";
        this.tabTransaksi.Size = new System.Drawing.Size(1092, 537);
        this.tabTransaksi.TabIndex = 1;
        this.tabTransaksi.Text = "Transaksi";
        this.tabTransaksi.UseVisualStyleBackColor = true;
        //
        // tabMaster
        //
        this.tabMaster.Location = new System.Drawing.Point(4, 26);
        this.tabMaster.Name = "tabMaster";
        this.tabMaster.Size = new System.Drawing.Size(1092, 537);
        this.tabMaster.TabIndex = 2;
        this.tabMaster.Text = "Master Barang";
        this.tabMaster.UseVisualStyleBackColor = true;
        //
        // tabRiwayat
        //
        this.tabRiwayat.Location = new System.Drawing.Point(4, 26);
        this.tabRiwayat.Name = "tabRiwayat";
        this.tabRiwayat.Size = new System.Drawing.Size(1092, 537);
        this.tabRiwayat.TabIndex = 3;
        this.tabRiwayat.Text = "Riwayat";
        this.tabRiwayat.UseVisualStyleBackColor = true;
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
        this.ClientSize = new System.Drawing.Size(1100, 700);
        this.Controls.Add(this.tabMain);
        this.Controls.Add(this.statusUtama);
        this.Controls.Add(this.pnlHeader);
        this.Controls.Add(this.toolUtama);
        this.Controls.Add(this.menuUtama);
        this.MainMenuStrip = this.menuUtama;
        this.MinimumSize = new System.Drawing.Size(1024, 640);
        this.Name = "FormMain";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "SpecPOS — Point of Sale Spesialis Komputer & Spesifikasi";
        this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
        this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormMain_FormClosing);
        this.Load += new System.EventHandler(this.FormMain_Load);
        this.menuUtama.ResumeLayout(false);
        this.menuUtama.PerformLayout();
        this.toolUtama.ResumeLayout(false);
        this.toolUtama.PerformLayout();
        this.statusUtama.ResumeLayout(false);
        this.statusUtama.PerformLayout();
        this.pnlHeader.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
        this.grpRingkasan.ResumeLayout(false);
        this.grpIndikator.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.picLogoDashboard)).EndInit();
        this.tabDashboard.ResumeLayout(false);
        this.tabMain.ResumeLayout(false);
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
