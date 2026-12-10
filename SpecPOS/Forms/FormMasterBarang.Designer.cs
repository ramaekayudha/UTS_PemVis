namespace SpecPOS.Forms;

partial class FormMasterBarang
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.PictureBox picLogo;
    private System.Windows.Forms.Label lblInstitusi;
    private System.Windows.Forms.Label lblJudul;
    private System.Windows.Forms.Label lblJam;
    private System.Windows.Forms.Label lblFooter;
    private System.Windows.Forms.Timer tmrJam;
    private System.Windows.Forms.SplitContainer splitMaster;
    private System.Windows.Forms.GroupBox grpData;
    private System.Windows.Forms.Label lblKode;
    private System.Windows.Forms.TextBox txtKode;
    private System.Windows.Forms.Label lblNama;
    private System.Windows.Forms.TextBox txtNama;
    private System.Windows.Forms.Label lblKategori;
    private System.Windows.Forms.ComboBox cmbKategori;
    private System.Windows.Forms.Label lblSpesifikasi;
    private System.Windows.Forms.TextBox txtSpesifikasi;
    private System.Windows.Forms.Label lblHarga;
    private System.Windows.Forms.NumericUpDown numHarga;
    private System.Windows.Forms.Label lblStok;
    private System.Windows.Forms.NumericUpDown numStok;
    private System.Windows.Forms.Label lblGaransi;
    private System.Windows.Forms.NumericUpDown numGaransi;
    private System.Windows.Forms.Label lblStatusStok;
    private System.Windows.Forms.ComboBox cmbStatusStok;
    private System.Windows.Forms.Label lblDeskripsi;
    private System.Windows.Forms.TextBox txtDeskripsi;
    private System.Windows.Forms.GroupBox grpSerial;
    private System.Windows.Forms.TextBox txtSerial;
    private System.Windows.Forms.Button btnTambahSerial;
    private System.Windows.Forms.ListBox lstSerial;
    private System.Windows.Forms.Button btnHapusSerial;
    private System.Windows.Forms.CheckBox chkSinkron;
    private System.Windows.Forms.GroupBox grpAksi;
    private System.Windows.Forms.Label lblCari;
    private System.Windows.Forms.TextBox txtCari;
    private System.Windows.Forms.FlowLayoutPanel flpAksi;
    private System.Windows.Forms.Button btnCari;
    private System.Windows.Forms.Button btnSimpan;
    private System.Windows.Forms.Button btnEdit;
    private System.Windows.Forms.Button btnHapus;
    private System.Windows.Forms.Button btnBatal;
    private System.Windows.Forms.Panel pnlInfo;
    private System.Windows.Forms.Label lblJumlah;
    private System.Windows.Forms.DataGridView dgvBarang;
    private System.Windows.Forms.DataGridViewTextBoxColumn colKode;
    private System.Windows.Forms.DataGridViewTextBoxColumn colNama;
    private System.Windows.Forms.DataGridViewTextBoxColumn colKategori;
    private System.Windows.Forms.DataGridViewTextBoxColumn colSpek;
    private System.Windows.Forms.DataGridViewTextBoxColumn colHarga;
    private System.Windows.Forms.DataGridViewTextBoxColumn colStok;
    private System.Windows.Forms.DataGridViewTextBoxColumn colGaransi;
    private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.pnlHeader = new System.Windows.Forms.Panel();
        this.picLogo = new System.Windows.Forms.PictureBox();
        this.lblInstitusi = new System.Windows.Forms.Label();
        this.lblJudul = new System.Windows.Forms.Label();
        this.lblJam = new System.Windows.Forms.Label();
        this.splitMaster = new System.Windows.Forms.SplitContainer();
        this.grpData = new System.Windows.Forms.GroupBox();
        this.lblKode = new System.Windows.Forms.Label();
        this.txtKode = new System.Windows.Forms.TextBox();
        this.lblNama = new System.Windows.Forms.Label();
        this.txtNama = new System.Windows.Forms.TextBox();
        this.lblKategori = new System.Windows.Forms.Label();
        this.cmbKategori = new System.Windows.Forms.ComboBox();
        this.lblSpesifikasi = new System.Windows.Forms.Label();
        this.txtSpesifikasi = new System.Windows.Forms.TextBox();
        this.lblHarga = new System.Windows.Forms.Label();
        this.numHarga = new System.Windows.Forms.NumericUpDown();
        this.lblStok = new System.Windows.Forms.Label();
        this.numStok = new System.Windows.Forms.NumericUpDown();
        this.lblGaransi = new System.Windows.Forms.Label();
        this.numGaransi = new System.Windows.Forms.NumericUpDown();
        this.lblStatusStok = new System.Windows.Forms.Label();
        this.cmbStatusStok = new System.Windows.Forms.ComboBox();
        this.lblDeskripsi = new System.Windows.Forms.Label();
        this.txtDeskripsi = new System.Windows.Forms.TextBox();
        this.grpSerial = new System.Windows.Forms.GroupBox();
        this.txtSerial = new System.Windows.Forms.TextBox();
        this.btnTambahSerial = new System.Windows.Forms.Button();
        this.lstSerial = new System.Windows.Forms.ListBox();
        this.btnHapusSerial = new System.Windows.Forms.Button();
        this.chkSinkron = new System.Windows.Forms.CheckBox();
        this.grpAksi = new System.Windows.Forms.GroupBox();
        this.lblCari = new System.Windows.Forms.Label();
        this.txtCari = new System.Windows.Forms.TextBox();
        this.flpAksi = new System.Windows.Forms.FlowLayoutPanel();
        this.btnCari = new System.Windows.Forms.Button();
        this.btnSimpan = new System.Windows.Forms.Button();
        this.btnEdit = new System.Windows.Forms.Button();
        this.btnHapus = new System.Windows.Forms.Button();
        this.btnBatal = new System.Windows.Forms.Button();
        this.pnlInfo = new System.Windows.Forms.Panel();
        this.lblJumlah = new System.Windows.Forms.Label();
        this.dgvBarang = new System.Windows.Forms.DataGridView();
        this.colKode = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colNama = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colKategori = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colSpek = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colHarga = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colStok = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colGaransi = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.lblFooter = new System.Windows.Forms.Label();
        this.tmrJam = new System.Windows.Forms.Timer(this.components);
        this.pnlHeader.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.splitMaster)).BeginInit();
        this.splitMaster.Panel1.SuspendLayout();
        this.splitMaster.Panel2.SuspendLayout();
        this.splitMaster.SuspendLayout();
        this.grpData.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numHarga)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numStok)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numGaransi)).BeginInit();
        this.grpSerial.SuspendLayout();
        this.grpAksi.SuspendLayout();
        this.flpAksi.SuspendLayout();
        this.pnlInfo.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvBarang)).BeginInit();
        this.SuspendLayout();
        //
        // pnlHeader
        //
        this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
        this.pnlHeader.Controls.Add(this.picLogo);
        this.pnlHeader.Controls.Add(this.lblInstitusi);
        this.pnlHeader.Controls.Add(this.lblJudul);
        this.pnlHeader.Controls.Add(this.lblJam);
        this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlHeader.Name = "pnlHeader";
        this.pnlHeader.Size = new System.Drawing.Size(1140, 56);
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
        this.lblInstitusi.Size = new System.Drawing.Size(320, 18);
        this.lblInstitusi.Text = "UNIVERSITAS SIBER ASIA";
        //
        // lblJudul
        //
        this.lblJudul.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
        this.lblJudul.ForeColor = System.Drawing.Color.White;
        this.lblJudul.Location = new System.Drawing.Point(56, 27);
        this.lblJudul.Name = "lblJudul";
        this.lblJudul.Size = new System.Drawing.Size(460, 26);
        this.lblJudul.Text = "Master Barang";
        //
        // lblJam
        //
        this.lblJam.Font = new System.Drawing.Font("Segoe UI", 9.75F);
        this.lblJam.ForeColor = System.Drawing.Color.White;
        this.lblJam.Location = new System.Drawing.Point(740, 18);
        this.lblJam.Name = "lblJam";
        this.lblJam.Size = new System.Drawing.Size(388, 22);
        this.lblJam.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // grpData
        //
        this.grpData.Controls.Add(this.lblKode);
        this.grpData.Controls.Add(this.txtKode);
        this.grpData.Controls.Add(this.lblNama);
        this.grpData.Controls.Add(this.txtNama);
        this.grpData.Controls.Add(this.lblKategori);
        this.grpData.Controls.Add(this.cmbKategori);
        this.grpData.Controls.Add(this.lblSpesifikasi);
        this.grpData.Controls.Add(this.txtSpesifikasi);
        this.grpData.Controls.Add(this.lblHarga);
        this.grpData.Controls.Add(this.numHarga);
        this.grpData.Controls.Add(this.lblStok);
        this.grpData.Controls.Add(this.numStok);
        this.grpData.Controls.Add(this.lblGaransi);
        this.grpData.Controls.Add(this.numGaransi);
        this.grpData.Controls.Add(this.lblStatusStok);
        this.grpData.Controls.Add(this.cmbStatusStok);
        this.grpData.Controls.Add(this.lblDeskripsi);
        this.grpData.Controls.Add(this.txtDeskripsi);
        this.grpData.Dock = System.Windows.Forms.DockStyle.Top;
        this.grpData.Name = "grpData";
        this.grpData.Size = new System.Drawing.Size(428, 382);
        this.grpData.TabIndex = 0;
        this.grpData.TabStop = false;
        this.grpData.Text = "Data Barang";
        //
        // lblKode
        //
        this.lblKode.Location = new System.Drawing.Point(16, 26);
        this.lblKode.Name = "lblKode";
        this.lblKode.Size = new System.Drawing.Size(120, 20);
        this.lblKode.Text = "Kode Barang";
        //
        // txtKode
        //
        this.txtKode.Location = new System.Drawing.Point(142, 23);
        this.txtKode.MaxLength = 10;
        this.txtKode.Name = "txtKode";
        this.txtKode.Size = new System.Drawing.Size(262, 25);
        this.txtKode.TabIndex = 0;
        //
        // lblNama
        //
        this.lblNama.Location = new System.Drawing.Point(16, 58);
        this.lblNama.Name = "lblNama";
        this.lblNama.Size = new System.Drawing.Size(120, 20);
        this.lblNama.Text = "Nama Barang";
        //
        // txtNama
        //
        this.txtNama.Location = new System.Drawing.Point(142, 55);
        this.txtNama.MaxLength = 80;
        this.txtNama.Name = "txtNama";
        this.txtNama.Size = new System.Drawing.Size(262, 25);
        this.txtNama.TabIndex = 1;
        //
        // lblKategori
        //
        this.lblKategori.Location = new System.Drawing.Point(16, 90);
        this.lblKategori.Name = "lblKategori";
        this.lblKategori.Size = new System.Drawing.Size(120, 20);
        this.lblKategori.Text = "Kategori";
        //
        // cmbKategori
        //
        this.cmbKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbKategori.Location = new System.Drawing.Point(142, 87);
        this.cmbKategori.Name = "cmbKategori";
        this.cmbKategori.Size = new System.Drawing.Size(262, 25);
        this.cmbKategori.TabIndex = 2;
        //
        // lblSpesifikasi
        //
        this.lblSpesifikasi.Location = new System.Drawing.Point(16, 122);
        this.lblSpesifikasi.Name = "lblSpesifikasi";
        this.lblSpesifikasi.Size = new System.Drawing.Size(120, 20);
        this.lblSpesifikasi.Text = "Spesifikasi";
        //
        // txtSpesifikasi
        //
        this.txtSpesifikasi.Location = new System.Drawing.Point(142, 119);
        this.txtSpesifikasi.Multiline = true;
        this.txtSpesifikasi.Name = "txtSpesifikasi";
        this.txtSpesifikasi.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtSpesifikasi.Size = new System.Drawing.Size(262, 46);
        this.txtSpesifikasi.TabIndex = 3;
        //
        // lblHarga
        //
        this.lblHarga.Location = new System.Drawing.Point(16, 176);
        this.lblHarga.Name = "lblHarga";
        this.lblHarga.Size = new System.Drawing.Size(120, 20);
        this.lblHarga.Text = "Harga (Rp)";
        //
        // numHarga
        //
        this.numHarga.Location = new System.Drawing.Point(142, 173);
        this.numHarga.Maximum = new decimal(new int[] { 500000000, 0, 0, 0 });
        this.numHarga.Name = "numHarga";
        this.numHarga.Size = new System.Drawing.Size(262, 25);
        this.numHarga.TabIndex = 4;
        this.numHarga.ThousandsSeparator = true;
        //
        // lblStok
        //
        this.lblStok.Location = new System.Drawing.Point(16, 208);
        this.lblStok.Name = "lblStok";
        this.lblStok.Size = new System.Drawing.Size(120, 20);
        this.lblStok.Text = "Stok Unit";
        //
        // numStok
        //
        this.numStok.Location = new System.Drawing.Point(142, 205);
        this.numStok.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
        this.numStok.Name = "numStok";
        this.numStok.Size = new System.Drawing.Size(262, 25);
        this.numStok.TabIndex = 5;
        this.numStok.ValueChanged += new System.EventHandler(this.numStok_ValueChanged);
        //
        // lblGaransi
        //
        this.lblGaransi.Location = new System.Drawing.Point(16, 240);
        this.lblGaransi.Name = "lblGaransi";
        this.lblGaransi.Size = new System.Drawing.Size(120, 20);
        this.lblGaransi.Text = "Garansi (bulan)";
        //
        // numGaransi
        //
        this.numGaransi.Location = new System.Drawing.Point(142, 237);
        this.numGaransi.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
        this.numGaransi.Name = "numGaransi";
        this.numGaransi.Size = new System.Drawing.Size(262, 25);
        this.numGaransi.TabIndex = 6;
        //
        // lblStatusStok
        //
        this.lblStatusStok.Location = new System.Drawing.Point(16, 272);
        this.lblStatusStok.Name = "lblStatusStok";
        this.lblStatusStok.Size = new System.Drawing.Size(120, 20);
        this.lblStatusStok.Text = "Status Stok";
        //
        // cmbStatusStok
        //
        this.cmbStatusStok.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbStatusStok.Location = new System.Drawing.Point(142, 269);
        this.cmbStatusStok.Name = "cmbStatusStok";
        this.cmbStatusStok.Size = new System.Drawing.Size(262, 25);
        this.cmbStatusStok.TabIndex = 7;
        //
        // lblDeskripsi
        //
        this.lblDeskripsi.Location = new System.Drawing.Point(16, 304);
        this.lblDeskripsi.Name = "lblDeskripsi";
        this.lblDeskripsi.Size = new System.Drawing.Size(120, 20);
        this.lblDeskripsi.Text = "Deskripsi";
        //
        // txtDeskripsi
        //
        this.txtDeskripsi.Location = new System.Drawing.Point(142, 301);
        this.txtDeskripsi.Multiline = true;
        this.txtDeskripsi.Name = "txtDeskripsi";
        this.txtDeskripsi.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtDeskripsi.Size = new System.Drawing.Size(262, 66);
        this.txtDeskripsi.TabIndex = 8;
        //
        // grpSerial
        //
        this.grpSerial.Controls.Add(this.txtSerial);
        this.grpSerial.Controls.Add(this.btnTambahSerial);
        this.grpSerial.Controls.Add(this.lstSerial);
        this.grpSerial.Controls.Add(this.btnHapusSerial);
        this.grpSerial.Controls.Add(this.chkSinkron);
        this.grpSerial.Dock = System.Windows.Forms.DockStyle.Top;
        this.grpSerial.Name = "grpSerial";
        this.grpSerial.Size = new System.Drawing.Size(428, 194);
        this.grpSerial.TabIndex = 1;
        this.grpSerial.TabStop = false;
        this.grpSerial.Text = "Manajemen Nomor Seri";
        //
        // txtSerial
        //
        this.txtSerial.Location = new System.Drawing.Point(16, 26);
        this.txtSerial.MaxLength = 24;
        this.txtSerial.Name = "txtSerial";
        this.txtSerial.Size = new System.Drawing.Size(230, 25);
        this.txtSerial.TabIndex = 0;
        //
        // btnTambahSerial
        //
        this.btnTambahSerial.Location = new System.Drawing.Point(252, 25);
        this.btnTambahSerial.Name = "btnTambahSerial";
        this.btnTambahSerial.Size = new System.Drawing.Size(152, 27);
        this.btnTambahSerial.Text = "Tambah SN";
        this.btnTambahSerial.UseVisualStyleBackColor = true;
        this.btnTambahSerial.Click += new System.EventHandler(this.btnTambahSerial_Click);
        //
        // lstSerial
        //
        this.lstSerial.Font = new System.Drawing.Font("Consolas", 9.75F);
        this.lstSerial.IntegralHeight = false;
        this.lstSerial.ItemHeight = 16;
        this.lstSerial.Location = new System.Drawing.Point(16, 58);
        this.lstSerial.Name = "lstSerial";
        this.lstSerial.SelectionMode = System.Windows.Forms.SelectionMode.One;
        this.lstSerial.Size = new System.Drawing.Size(388, 88);
        this.lstSerial.TabIndex = 1;
        //
        // btnHapusSerial
        //
        this.btnHapusSerial.Location = new System.Drawing.Point(16, 154);
        this.btnHapusSerial.Name = "btnHapusSerial";
        this.btnHapusSerial.Size = new System.Drawing.Size(152, 28);
        this.btnHapusSerial.Text = "Hapus SN Terpilih";
        this.btnHapusSerial.UseVisualStyleBackColor = true;
        this.btnHapusSerial.Click += new System.EventHandler(this.btnHapusSerial_Click);
        //
        // chkSinkron
        //
        this.chkSinkron.Checked = true;
        this.chkSinkron.CheckState = System.Windows.Forms.CheckState.Checked;
        this.chkSinkron.Location = new System.Drawing.Point(180, 156);
        this.chkSinkron.Name = "chkSinkron";
        this.chkSinkron.Size = new System.Drawing.Size(224, 24);
        this.chkSinkron.Text = "Stok & status ikut jumlah SN";
        this.chkSinkron.UseVisualStyleBackColor = true;
        this.chkSinkron.CheckedChanged += new System.EventHandler(this.chkSinkron_CheckedChanged);
        //
        // grpAksi
        //
        this.grpAksi.Controls.Add(this.lblCari);
        this.grpAksi.Controls.Add(this.txtCari);
        this.grpAksi.Controls.Add(this.flpAksi);
        this.grpAksi.Dock = System.Windows.Forms.DockStyle.Fill;
        this.grpAksi.Name = "grpAksi";
        this.grpAksi.Size = new System.Drawing.Size(428, 124);
        this.grpAksi.TabIndex = 2;
        this.grpAksi.TabStop = false;
        this.grpAksi.Text = "Aksi";
        //
        // lblCari
        //
        this.lblCari.Location = new System.Drawing.Point(16, 26);
        this.lblCari.Name = "lblCari";
        this.lblCari.Size = new System.Drawing.Size(120, 20);
        this.lblCari.Text = "Cari kode / nama";
        //
        // txtCari
        //
        this.txtCari.Location = new System.Drawing.Point(142, 23);
        this.txtCari.Name = "txtCari";
        this.txtCari.Size = new System.Drawing.Size(262, 25);
        this.txtCari.TabIndex = 0;
        this.txtCari.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCari_KeyDown);
        //
        // flpAksi
        //
        this.flpAksi.Controls.Add(this.btnCari);
        this.flpAksi.Controls.Add(this.btnSimpan);
        this.flpAksi.Controls.Add(this.btnEdit);
        this.flpAksi.Controls.Add(this.btnHapus);
        this.flpAksi.Controls.Add(this.btnBatal);
        this.flpAksi.Location = new System.Drawing.Point(12, 54);
        this.flpAksi.Name = "flpAksi";
        this.flpAksi.Size = new System.Drawing.Size(404, 62);
        this.flpAksi.TabIndex = 1;
        this.flpAksi.WrapContents = true;
        //
        // btnCari
        //
        this.btnCari.Location = new System.Drawing.Point(3, 3);
        this.btnCari.Name = "btnCari";
        this.btnCari.Size = new System.Drawing.Size(90, 30);
        this.btnCari.Text = "Cari";
        this.btnCari.UseVisualStyleBackColor = true;
        this.btnCari.Click += new System.EventHandler(this.btnCari_Click);
        //
        // btnSimpan
        //
        this.btnSimpan.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
        this.btnSimpan.ForeColor = System.Drawing.Color.White;
        this.btnSimpan.Location = new System.Drawing.Point(99, 3);
        this.btnSimpan.Name = "btnSimpan";
        this.btnSimpan.Size = new System.Drawing.Size(96, 30);
        this.btnSimpan.Text = "Simpan";
        this.btnSimpan.UseVisualStyleBackColor = false;
        this.btnSimpan.Click += new System.EventHandler(this.btnSimpan_Click);
        //
        // btnEdit
        //
        this.btnEdit.Location = new System.Drawing.Point(201, 3);
        this.btnEdit.Name = "btnEdit";
        this.btnEdit.Size = new System.Drawing.Size(84, 30);
        this.btnEdit.Text = "Edit";
        this.btnEdit.UseVisualStyleBackColor = true;
        this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
        //
        // btnHapus
        //
        this.btnHapus.Location = new System.Drawing.Point(291, 3);
        this.btnHapus.Name = "btnHapus";
        this.btnHapus.Size = new System.Drawing.Size(90, 30);
        this.btnHapus.Text = "Hapus";
        this.btnHapus.UseVisualStyleBackColor = true;
        this.btnHapus.Click += new System.EventHandler(this.btnHapus_Click);
        //
        // btnBatal
        //
        this.btnBatal.Location = new System.Drawing.Point(3, 39);
        this.btnBatal.Name = "btnBatal";
        this.btnBatal.Size = new System.Drawing.Size(90, 30);
        this.btnBatal.Text = "Batal / Baru";
        this.btnBatal.UseVisualStyleBackColor = true;
        this.btnBatal.Click += new System.EventHandler(this.btnBatal_Click);
        //
        // splitMaster
        //
        this.splitMaster.Dock = System.Windows.Forms.DockStyle.Fill;
        this.splitMaster.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
        this.splitMaster.Location = new System.Drawing.Point(0, 56);
        this.splitMaster.Name = "splitMaster";
        //
        // splitMaster.Panel1
        //
        this.splitMaster.Panel1.Controls.Add(this.grpAksi);
        this.splitMaster.Panel1.Controls.Add(this.grpSerial);
        this.splitMaster.Panel1.Controls.Add(this.grpData);
        this.splitMaster.Panel1MinSize = 428;
        //
        // splitMaster.Panel2
        //
        this.splitMaster.Panel2.Controls.Add(this.dgvBarang);
        this.splitMaster.Panel2.Controls.Add(this.pnlInfo);
        this.splitMaster.Panel2MinSize = 400;
        this.splitMaster.Size = new System.Drawing.Size(1140, 700);
        this.splitMaster.SplitterDistance = 428;
        //
        // pnlInfo
        //
        this.pnlInfo.Controls.Add(this.lblJumlah);
        this.pnlInfo.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlInfo.Name = "pnlInfo";
        this.pnlInfo.Size = new System.Drawing.Size(704, 34);
        //
        // lblJumlah
        //
        this.lblJumlah.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
        this.lblJumlah.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
        this.lblJumlah.Location = new System.Drawing.Point(8, 8);
        this.lblJumlah.Name = "lblJumlah";
        this.lblJumlah.Size = new System.Drawing.Size(688, 20);
        this.lblJumlah.Text = "Daftar barang";
        //
        // dgvBarang
        //
        this.dgvBarang.AllowUserToAddRows = false;
        this.dgvBarang.AllowUserToDeleteRows = false;
        this.dgvBarang.AllowUserToResizeRows = false;
        this.dgvBarang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvBarang.BackgroundColor = System.Drawing.Color.White;
        this.dgvBarang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvBarang.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colKode, this.colNama, this.colKategori, this.colSpek,
            this.colHarga, this.colStok, this.colGaransi, this.colStatus});
        this.dgvBarang.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvBarang.MultiSelect = false;
        this.dgvBarang.Name = "dgvBarang";
        this.dgvBarang.ReadOnly = true;
        this.dgvBarang.RowHeadersVisible = false;
        this.dgvBarang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvBarang.Size = new System.Drawing.Size(704, 666);
        this.dgvBarang.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBarang_CellClick);
        //
        // colKode
        //
        this.colKode.HeaderText = "Kode";
        this.colKode.Name = "colKode";
        this.colKode.ReadOnly = true;
        this.colKode.FillWeight = 9F;
        //
        // colNama
        //
        this.colNama.HeaderText = "Nama";
        this.colNama.Name = "colNama";
        this.colNama.ReadOnly = true;
        this.colNama.FillWeight = 22F;
        //
        // colKategori
        //
        this.colKategori.HeaderText = "Kategori";
        this.colKategori.Name = "colKategori";
        this.colKategori.ReadOnly = true;
        this.colKategori.FillWeight = 11F;
        //
        // colSpek
        //
        this.colSpek.HeaderText = "Spesifikasi";
        this.colSpek.Name = "colSpek";
        this.colSpek.ReadOnly = true;
        this.colSpek.FillWeight = 26F;
        //
        // colHarga
        //
        this.colHarga.HeaderText = "Harga";
        this.colHarga.Name = "colHarga";
        this.colHarga.ReadOnly = true;
        this.colHarga.FillWeight = 14F;
        //
        // colStok
        //
        this.colStok.HeaderText = "Stok";
        this.colStok.Name = "colStok";
        this.colStok.ReadOnly = true;
        this.colStok.FillWeight = 7F;
        //
        // colGaransi
        //
        this.colGaransi.HeaderText = "Garansi";
        this.colGaransi.Name = "colGaransi";
        this.colGaransi.ReadOnly = true;
        this.colGaransi.FillWeight = 6F;
        //
        // colStatus
        //
        this.colStatus.HeaderText = "Status";
        this.colStatus.Name = "colStatus";
        this.colStatus.ReadOnly = true;
        this.colStatus.FillWeight = 8F;
        //
        // lblFooter
        //
        this.lblFooter.BackColor = System.Drawing.Color.FromArgb(224, 224, 224);
        this.lblFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(97, 97, 97);
        this.lblFooter.Name = "lblFooter";
        this.lblFooter.Size = new System.Drawing.Size(1140, 24);
        this.lblFooter.Text = "Footer";
        //
        // tmrJam
        //
        this.tmrJam.Interval = 1000;
        this.tmrJam.Tick += new System.EventHandler(this.tmrJam_Tick);
        //
        // FormMasterBarang
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
        this.ClientSize = new System.Drawing.Size(1140, 780);
        this.Controls.Add(this.splitMaster);
        this.Controls.Add(this.lblFooter);
        this.Controls.Add(this.pnlHeader);
        this.Name = "FormMasterBarang";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Master Barang";
        this.Load += new System.EventHandler(this.FormMasterBarang_Load);
        this.pnlHeader.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
        this.grpData.ResumeLayout(false);
        this.grpData.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numHarga)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numStok)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numGaransi)).EndInit();
        this.grpSerial.ResumeLayout(false);
        this.grpAksi.ResumeLayout(false);
        this.grpAksi.PerformLayout();
        this.flpAksi.ResumeLayout(false);
        this.pnlInfo.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.dgvBarang)).EndInit();
        this.splitMaster.Panel1.ResumeLayout(false);
        this.splitMaster.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.splitMaster)).EndInit();
        this.splitMaster.ResumeLayout(false);
        this.ResumeLayout(false);
    }
}
