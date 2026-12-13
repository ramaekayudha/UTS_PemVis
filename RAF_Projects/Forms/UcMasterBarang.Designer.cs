namespace RAF_Projects.Forms;

partial class UcMasterBarang
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Label lblFooter;
    private System.Windows.Forms.SplitContainer splitMaster;
    private System.Windows.Forms.FlowLayoutPanel flpKiri;
    private System.Windows.Forms.GroupBox grpData;
    private System.Windows.Forms.TableLayoutPanel tlpData;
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
    private System.Windows.Forms.TableLayoutPanel tlpSerial;
    private System.Windows.Forms.TextBox txtSerial;
    private System.Windows.Forms.Button btnTambahSerial;
    private System.Windows.Forms.ListBox lstSerial;
    private System.Windows.Forms.FlowLayoutPanel flpSerial;
    private System.Windows.Forms.Button btnHapusSerial;
    private System.Windows.Forms.CheckBox chkSinkron;
    private System.Windows.Forms.GroupBox grpAksi;
    private System.Windows.Forms.TableLayoutPanel tlpAksi;
    private System.Windows.Forms.Label lblCari;
    private System.Windows.Forms.TextBox txtCari;
    private System.Windows.Forms.FlowLayoutPanel flpAksi;
    private System.Windows.Forms.Button btnCari;
    private System.Windows.Forms.Button btnSimpan;
    private System.Windows.Forms.Button btnEdit;
    private System.Windows.Forms.Button btnHapus;
    private System.Windows.Forms.Button btnBatal;
    private System.Windows.Forms.TableLayoutPanel pnlInfo;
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
        this.splitMaster = new System.Windows.Forms.SplitContainer();
        this.flpKiri = new System.Windows.Forms.FlowLayoutPanel();
        this.grpData = new System.Windows.Forms.GroupBox();
        this.tlpData = new System.Windows.Forms.TableLayoutPanel();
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
        this.tlpSerial = new System.Windows.Forms.TableLayoutPanel();
        this.txtSerial = new System.Windows.Forms.TextBox();
        this.btnTambahSerial = new System.Windows.Forms.Button();
        this.lstSerial = new System.Windows.Forms.ListBox();
        this.flpSerial = new System.Windows.Forms.FlowLayoutPanel();
        this.btnHapusSerial = new System.Windows.Forms.Button();
        this.chkSinkron = new System.Windows.Forms.CheckBox();
        this.grpAksi = new System.Windows.Forms.GroupBox();
        this.tlpAksi = new System.Windows.Forms.TableLayoutPanel();
        this.lblCari = new System.Windows.Forms.Label();
        this.txtCari = new System.Windows.Forms.TextBox();
        this.flpAksi = new System.Windows.Forms.FlowLayoutPanel();
        this.btnCari = new System.Windows.Forms.Button();
        this.btnSimpan = new System.Windows.Forms.Button();
        this.btnEdit = new System.Windows.Forms.Button();
        this.btnHapus = new System.Windows.Forms.Button();
        this.btnBatal = new System.Windows.Forms.Button();
        this.pnlInfo = new System.Windows.Forms.TableLayoutPanel();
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
        ((System.ComponentModel.ISupportInitialize)(this.splitMaster)).BeginInit();
        this.splitMaster.Panel1.SuspendLayout();
        this.splitMaster.Panel2.SuspendLayout();
        this.splitMaster.SuspendLayout();
        this.flpKiri.SuspendLayout();
        this.grpData.SuspendLayout();
        this.tlpData.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numHarga)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numStok)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numGaransi)).BeginInit();
        this.grpSerial.SuspendLayout();
        this.tlpSerial.SuspendLayout();
        this.flpSerial.SuspendLayout();
        this.grpAksi.SuspendLayout();
        this.tlpAksi.SuspendLayout();
        this.flpAksi.SuspendLayout();
        this.pnlInfo.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvBarang)).BeginInit();
        this.SuspendLayout();
        //
        // tlpData
        //
        this.tlpData.ColumnCount = 2;
        this.tlpData.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpData.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpData.Controls.Add(this.lblKode, 0, 0);
        this.tlpData.Controls.Add(this.txtKode, 1, 0);
        this.tlpData.Controls.Add(this.lblNama, 0, 1);
        this.tlpData.Controls.Add(this.txtNama, 1, 1);
        this.tlpData.Controls.Add(this.lblKategori, 0, 2);
        this.tlpData.Controls.Add(this.cmbKategori, 1, 2);
        this.tlpData.Controls.Add(this.lblSpesifikasi, 0, 3);
        this.tlpData.Controls.Add(this.txtSpesifikasi, 1, 3);
        this.tlpData.Controls.Add(this.lblHarga, 0, 4);
        this.tlpData.Controls.Add(this.numHarga, 1, 4);
        this.tlpData.Controls.Add(this.lblStok, 0, 5);
        this.tlpData.Controls.Add(this.numStok, 1, 5);
        this.tlpData.Controls.Add(this.lblGaransi, 0, 6);
        this.tlpData.Controls.Add(this.numGaransi, 1, 6);
        this.tlpData.Controls.Add(this.lblStatusStok, 0, 7);
        this.tlpData.Controls.Add(this.cmbStatusStok, 1, 7);
        this.tlpData.Controls.Add(this.lblDeskripsi, 0, 8);
        this.tlpData.Controls.Add(this.txtDeskripsi, 1, 8);
        this.tlpData.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpData.Name = "tlpData";
        this.tlpData.RowCount = 9;
        this.tlpData.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
        this.tlpData.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
        this.tlpData.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
        this.tlpData.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
        this.tlpData.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
        this.tlpData.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
        this.tlpData.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
        this.tlpData.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
        // Baris Deskripsi memakai tinggi tetap agar kotak multiline tidak pernah
        // gepeng dan tidak menyisakan ruang kosong di bawah isinya.
        this.tlpData.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 70F));
        //
        // lblKode
        //
        this.lblKode.Anchor = System.Windows.Forms.AnchorStyles.None;
        this.lblKode.AutoSize = true;
        this.lblKode.Name = "lblKode";
        this.lblKode.Text = "Kode Barang";
        //
        // txtKode
        //
        this.txtKode.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtKode.Margin = new System.Windows.Forms.Padding(8, 3, 0, 3);
        this.txtKode.MaxLength = 10;
        this.txtKode.Name = "txtKode";
        this.txtKode.TabIndex = 0;
        //
        // lblNama
        //
        this.lblNama.Anchor = System.Windows.Forms.AnchorStyles.None;
        this.lblNama.AutoSize = true;
        this.lblNama.Name = "lblNama";
        this.lblNama.Text = "Nama Barang";
        //
        // txtNama
        //
        this.txtNama.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtNama.Margin = new System.Windows.Forms.Padding(8, 3, 0, 3);
        this.txtNama.MaxLength = 80;
        this.txtNama.Name = "txtNama";
        this.txtNama.TabIndex = 1;
        //
        // lblKategori
        //
        this.lblKategori.Anchor = System.Windows.Forms.AnchorStyles.None;
        this.lblKategori.AutoSize = true;
        this.lblKategori.Name = "lblKategori";
        this.lblKategori.Text = "Kategori";
        //
        // cmbKategori
        //
        this.cmbKategori.Dock = System.Windows.Forms.DockStyle.Fill;
        this.cmbKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbKategori.Margin = new System.Windows.Forms.Padding(8, 3, 0, 3);
        this.cmbKategori.Name = "cmbKategori";
        this.cmbKategori.TabIndex = 2;
        //
        // lblSpesifikasi
        //
        this.lblSpesifikasi.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblSpesifikasi.Name = "lblSpesifikasi";
        this.lblSpesifikasi.Text = "Spesifikasi";
        this.lblSpesifikasi.TextAlign = System.Drawing.ContentAlignment.TopLeft;
        //
        // txtSpesifikasi
        //
        this.txtSpesifikasi.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtSpesifikasi.Margin = new System.Windows.Forms.Padding(8, 3, 0, 3);
        this.txtSpesifikasi.Multiline = true;
        this.txtSpesifikasi.Name = "txtSpesifikasi";
        this.txtSpesifikasi.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtSpesifikasi.TabIndex = 3;
        //
        // lblHarga
        //
        this.lblHarga.Anchor = System.Windows.Forms.AnchorStyles.None;
        this.lblHarga.AutoSize = true;
        this.lblHarga.Name = "lblHarga";
        this.lblHarga.Text = "Harga (Rp)";
        //
        // numHarga
        //
        this.numHarga.Dock = System.Windows.Forms.DockStyle.Fill;
        this.numHarga.Maximum = new decimal(new int[] { 500000000, 0, 0, 0 });
        this.numHarga.Margin = new System.Windows.Forms.Padding(8, 3, 0, 3);
        this.numHarga.Name = "numHarga";
        this.numHarga.TabIndex = 4;
        this.numHarga.ThousandsSeparator = true;
        //
        // lblStok
        //
        this.lblStok.Anchor = System.Windows.Forms.AnchorStyles.None;
        this.lblStok.AutoSize = true;
        this.lblStok.Name = "lblStok";
        this.lblStok.Text = "Stok Unit";
        //
        // numStok
        //
        this.numStok.Dock = System.Windows.Forms.DockStyle.Fill;
        this.numStok.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
        this.numStok.Margin = new System.Windows.Forms.Padding(8, 3, 0, 3);
        this.numStok.Name = "numStok";
        this.numStok.TabIndex = 5;
        this.numStok.ValueChanged += new System.EventHandler(this.numStok_ValueChanged);
        //
        // lblGaransi
        //
        this.lblGaransi.Anchor = System.Windows.Forms.AnchorStyles.None;
        this.lblGaransi.AutoSize = true;
        this.lblGaransi.Name = "lblGaransi";
        this.lblGaransi.Text = "Garansi (bulan)";
        //
        // numGaransi
        //
        this.numGaransi.Dock = System.Windows.Forms.DockStyle.Fill;
        this.numGaransi.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
        this.numGaransi.Margin = new System.Windows.Forms.Padding(8, 3, 0, 3);
        this.numGaransi.Name = "numGaransi";
        this.numGaransi.TabIndex = 6;
        //
        // lblStatusStok
        //
        this.lblStatusStok.Anchor = System.Windows.Forms.AnchorStyles.None;
        this.lblStatusStok.AutoSize = true;
        this.lblStatusStok.Name = "lblStatusStok";
        this.lblStatusStok.Text = "Status Stok";
        //
        // cmbStatusStok
        //
        this.cmbStatusStok.Dock = System.Windows.Forms.DockStyle.Fill;
        this.cmbStatusStok.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbStatusStok.Margin = new System.Windows.Forms.Padding(8, 3, 0, 3);
        this.cmbStatusStok.Name = "cmbStatusStok";
        this.cmbStatusStok.TabIndex = 7;
        //
        // lblDeskripsi
        //
        this.lblDeskripsi.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblDeskripsi.Name = "lblDeskripsi";
        this.lblDeskripsi.Text = "Deskripsi";
        this.lblDeskripsi.TextAlign = System.Drawing.ContentAlignment.TopLeft;
        //
        // txtDeskripsi
        //
        this.txtDeskripsi.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtDeskripsi.Margin = new System.Windows.Forms.Padding(8, 3, 0, 3);
        this.txtDeskripsi.Multiline = true;
        this.txtDeskripsi.Name = "txtDeskripsi";
        this.txtDeskripsi.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtDeskripsi.TabIndex = 8;
        //
        // grpData
        //
        this.grpData.Controls.Add(this.tlpData);
        // FlowLayoutPanel tidak mendukung Anchor Right; lebar grup dipakai tetap 330 px.
        this.grpData.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
        this.grpData.Margin = new System.Windows.Forms.Padding(0, 0, 0, 15);
        this.grpData.Name = "grpData";
        this.grpData.Padding = new System.Windows.Forms.Padding(16, 6, 16, 14);
        this.grpData.Size = new System.Drawing.Size(330, 376);
        this.grpData.TabIndex = 0;
        this.grpData.TabStop = false;
        this.grpData.Text = "Data Barang";
        //
        // tlpSerial
        //
        this.tlpSerial.ColumnCount = 2;
        this.tlpSerial.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpSerial.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpSerial.Controls.Add(this.txtSerial, 0, 0);
        this.tlpSerial.Controls.Add(this.btnTambahSerial, 1, 0);
        this.tlpSerial.Controls.Add(this.lstSerial, 0, 1);
        this.tlpSerial.Controls.Add(this.flpSerial, 0, 2);
        this.tlpSerial.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpSerial.Name = "tlpSerial";
        this.tlpSerial.RowCount = 3;
        // Baris 0 dan 2 harus menampung tinggi kontrol + margin, tidak hanya tinggi kontrol.
        this.tlpSerial.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
        this.tlpSerial.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        // Hapus SN dan checkbox sinkron melebar setelah penskalaan DPI, jadi butuh dua baris.
        this.tlpSerial.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 76F));
        this.tlpSerial.SetColumnSpan(this.lstSerial, 2);
        this.tlpSerial.SetColumnSpan(this.flpSerial, 2);
        //
        // txtSerial
        //
        this.txtSerial.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtSerial.Margin = new System.Windows.Forms.Padding(0, 5, 8, 5);
        this.txtSerial.MaxLength = 24;
        this.txtSerial.Name = "txtSerial";
        this.txtSerial.TabIndex = 0;
        //
        // btnTambahSerial
        //
        this.btnTambahSerial.Anchor = System.Windows.Forms.AnchorStyles.None;
        this.btnTambahSerial.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
        this.btnTambahSerial.Name = "btnTambahSerial";
        this.btnTambahSerial.Size = new System.Drawing.Size(140, 28);
        this.btnTambahSerial.Text = "Tambah SN";
        this.btnTambahSerial.UseVisualStyleBackColor = true;
        this.btnTambahSerial.Click += new System.EventHandler(this.btnTambahSerial_Click);
        //
        // lstSerial
        //
        this.lstSerial.Font = new System.Drawing.Font("Consolas", 9.75F);
        this.lstSerial.IntegralHeight = false;
        this.lstSerial.ItemHeight = 16;
        this.lstSerial.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lstSerial.MinimumSize = new System.Drawing.Size(0, 60);
        this.lstSerial.Name = "lstSerial";
        this.lstSerial.SelectionMode = System.Windows.Forms.SelectionMode.One;
        this.lstSerial.TabIndex = 1;
        //
        // flpSerial
        //
        this.flpSerial.Controls.Add(this.btnHapusSerial);
        this.flpSerial.Controls.Add(this.chkSinkron);
        this.flpSerial.Dock = System.Windows.Forms.DockStyle.Fill;
        this.flpSerial.Name = "flpSerial";
        this.flpSerial.WrapContents = true;
        //
        // btnHapusSerial
        //
        this.btnHapusSerial.Anchor = System.Windows.Forms.AnchorStyles.None;
        this.btnHapusSerial.Name = "btnHapusSerial";
        this.btnHapusSerial.Size = new System.Drawing.Size(150, 28);
        this.btnHapusSerial.Text = "Hapus SN Terpilih";
        this.btnHapusSerial.UseVisualStyleBackColor = true;
        this.btnHapusSerial.Click += new System.EventHandler(this.btnHapusSerial_Click);
        //
        // chkSinkron
        //
        this.chkSinkron.Anchor = System.Windows.Forms.AnchorStyles.None;
        this.chkSinkron.Checked = true;
        this.chkSinkron.CheckState = System.Windows.Forms.CheckState.Checked;
        this.chkSinkron.Margin = new System.Windows.Forms.Padding(10, 3, 3, 3);
        this.chkSinkron.AutoSize = true;
        this.chkSinkron.Name = "chkSinkron";
        this.chkSinkron.Text = "Stok & status ikut jumlah SN";
        this.chkSinkron.UseVisualStyleBackColor = true;
        this.chkSinkron.CheckedChanged += new System.EventHandler(this.chkSinkron_CheckedChanged);
        //
        // grpSerial
        //
        this.grpSerial.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
        this.grpSerial.Controls.Add(this.tlpSerial);
        this.grpSerial.Margin = new System.Windows.Forms.Padding(0, 0, 0, 15);
        this.grpSerial.Name = "grpSerial";
        this.grpSerial.Padding = new System.Windows.Forms.Padding(16, 6, 16, 14);
        this.grpSerial.Size = new System.Drawing.Size(330, 252);
        this.grpSerial.TabIndex = 1;
        this.grpSerial.TabStop = false;
        this.grpSerial.Text = "Manajemen Nomor Seri";
        //
        // tlpAksi
        //
        this.tlpAksi.ColumnCount = 2;
        this.tlpAksi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpAksi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpAksi.Controls.Add(this.lblCari, 0, 0);
        this.tlpAksi.Controls.Add(this.txtCari, 1, 0);
        this.tlpAksi.Controls.Add(this.flpAksi, 0, 1);
        this.tlpAksi.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpAksi.Name = "tlpAksi";
        this.tlpAksi.RowCount = 2;
        this.tlpAksi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
        this.tlpAksi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpAksi.SetColumnSpan(this.flpAksi, 2);
        //
        // lblCari
        //
        this.lblCari.Anchor = System.Windows.Forms.AnchorStyles.None;
        this.lblCari.AutoSize = true;
        this.lblCari.Name = "lblCari";
        this.lblCari.Text = "Cari kode / nama";
        //
        // txtCari
        //
        this.txtCari.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtCari.Margin = new System.Windows.Forms.Padding(8, 4, 0, 4);
        this.txtCari.Name = "txtCari";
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
        this.flpAksi.Dock = System.Windows.Forms.DockStyle.Fill;
        this.flpAksi.Name = "flpAksi";
        this.flpAksi.TabIndex = 1;
        this.flpAksi.WrapContents = true;
        //
        // btnCari
        //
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
        this.btnSimpan.Name = "btnSimpan";
        this.btnSimpan.Size = new System.Drawing.Size(96, 30);
        this.btnSimpan.Text = "Simpan";
        this.btnSimpan.UseVisualStyleBackColor = false;
        this.btnSimpan.Click += new System.EventHandler(this.btnSimpan_Click);
        //
        // btnEdit
        //
        this.btnEdit.Name = "btnEdit";
        this.btnEdit.Size = new System.Drawing.Size(84, 30);
        this.btnEdit.Text = "Edit";
        this.btnEdit.UseVisualStyleBackColor = true;
        this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
        //
        // btnHapus
        //
        this.btnHapus.Name = "btnHapus";
        this.btnHapus.Size = new System.Drawing.Size(90, 30);
        this.btnHapus.Text = "Hapus";
        this.btnHapus.UseVisualStyleBackColor = true;
        this.btnHapus.Click += new System.EventHandler(this.btnHapus_Click);
        //
        // btnBatal
        //
        this.btnBatal.Name = "btnBatal";
        // "Batal / Baru" terpotong pada penskalaan DPI > 100%, jadi lebar dinaikkan.
        this.btnBatal.Size = new System.Drawing.Size(132, 30);
        this.btnBatal.Text = "Batal / Baru";
        this.btnBatal.UseVisualStyleBackColor = true;
        this.btnBatal.Click += new System.EventHandler(this.btnBatal_Click);
        //
        // grpAksi
        //
        this.grpAksi.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
        this.grpAksi.Controls.Add(this.tlpAksi);
        this.grpAksi.Margin = new System.Windows.Forms.Padding(0, 0, 0, 15);
        this.grpAksi.Name = "grpAksi";
        this.grpAksi.Padding = new System.Windows.Forms.Padding(16, 6, 16, 14);
        this.grpAksi.Size = new System.Drawing.Size(330, 152);
        this.grpAksi.TabIndex = 2;
        this.grpAksi.TabStop = false;
        this.grpAksi.Text = "Aksi";
        //
        // flpKiri — kolom input digerakkan TopDown supaya tidak ada ruang kosong di bawah
        //
        this.flpKiri.AutoScroll = true;
        this.flpKiri.Controls.Add(this.grpData);
        this.flpKiri.Controls.Add(this.grpSerial);
        this.flpKiri.Controls.Add(this.grpAksi);
        this.flpKiri.Dock = System.Windows.Forms.DockStyle.Left;
        this.flpKiri.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
        this.flpKiri.Name = "flpKiri";
        this.flpKiri.Padding = new System.Windows.Forms.Padding(10, 8, 4, 10);
        this.flpKiri.Size = new System.Drawing.Size(350, 700);
        this.flpKiri.WrapContents = false;
        //
        // splitMaster
        //
        this.splitMaster.Dock = System.Windows.Forms.DockStyle.Fill;
        this.splitMaster.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
        this.splitMaster.Name = "splitMaster";
        this.splitMaster.Panel1.Controls.Add(this.flpKiri);
        this.splitMaster.Panel1MinSize = 366;
        //
        // splitMaster.Panel2
        //
        this.splitMaster.Panel2.Controls.Add(this.dgvBarang);
        this.splitMaster.Panel2.Controls.Add(this.pnlInfo);
        this.splitMaster.Panel2MinSize = 400;
        this.splitMaster.Size = new System.Drawing.Size(1140, 700);
        this.splitMaster.SplitterDistance = 372;
        //
        // pnlInfo
        //
        this.pnlInfo.ColumnCount = 1;
        this.pnlInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.pnlInfo.Controls.Add(this.lblJumlah, 0, 0);
        this.pnlInfo.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlInfo.BackColor = System.Drawing.Color.White;
        this.pnlInfo.Name = "pnlInfo";
        this.pnlInfo.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
        this.pnlInfo.RowCount = 1;
        this.pnlInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.pnlInfo.Size = new System.Drawing.Size(704, 34);
        //
        // lblJumlah
        //
        this.lblJumlah.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblJumlah.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
        this.lblJumlah.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
        this.lblJumlah.Name = "lblJumlah";
        this.lblJumlah.Text = "Daftar barang";
        this.lblJumlah.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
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
        this.dgvBarang.Margin = new System.Windows.Forms.Padding(8, 6, 8, 8);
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
        this.colKode.FillWeight = 8F;
        //
        // colNama
        //
        this.colNama.HeaderText = "Nama";
        this.colNama.Name = "colNama";
        this.colNama.ReadOnly = true;
        this.colNama.FillWeight = 18F;
        //
        // colKategori
        //
        this.colKategori.HeaderText = "Kategori";
        this.colKategori.Name = "colKategori";
        this.colKategori.ReadOnly = true;
        this.colKategori.FillWeight = 10F;
        //
        // colSpek
        //
        this.colSpek.HeaderText = "Spesifikasi";
        this.colSpek.Name = "colSpek";
        this.colSpek.ReadOnly = true;
        this.colSpek.FillWeight = 32F;
        //
        // colHarga
        //
        this.colHarga.HeaderText = "Harga";
        this.colHarga.Name = "colHarga";
        this.colHarga.ReadOnly = true;
        this.colHarga.FillWeight = 13F;
        //
        // colStok
        //
        this.colStok.HeaderText = "Stok";
        this.colStok.Name = "colStok";
        this.colStok.ReadOnly = true;
        this.colStok.FillWeight = 6F;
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
        this.colStatus.FillWeight = 7F;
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
        // UcMasterBarang
        //
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
        this.Controls.Add(this.splitMaster);
        this.Controls.Add(this.lblFooter);
        this.Name = "UcMasterBarang";
        this.Load += new System.EventHandler(this.UcMasterBarang_Load);
        this.grpData.ResumeLayout(false);
        this.tlpData.ResumeLayout(false);
        this.tlpData.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numHarga)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numStok)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numGaransi)).EndInit();
        this.grpSerial.ResumeLayout(false);
        this.tlpSerial.ResumeLayout(false);
        this.tlpSerial.PerformLayout();
        this.flpSerial.ResumeLayout(false);
        this.flpSerial.PerformLayout();
        this.grpAksi.ResumeLayout(false);
        this.tlpAksi.ResumeLayout(false);
        this.tlpAksi.PerformLayout();
        this.flpAksi.ResumeLayout(false);
        this.pnlInfo.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.dgvBarang)).EndInit();
        this.flpKiri.ResumeLayout(false);
        this.splitMaster.Panel1.ResumeLayout(false);
        this.splitMaster.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.splitMaster)).EndInit();
        this.splitMaster.ResumeLayout(false);
        this.ResumeLayout(false);
    }
}
