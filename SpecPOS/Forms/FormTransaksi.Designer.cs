namespace SpecPOS.Forms;

partial class FormTransaksi
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.PictureBox picLogo;
    private System.Windows.Forms.Label lblInstitusi;
    private System.Windows.Forms.Label lblJudul;
    private System.Windows.Forms.Label lblJam;
    private System.Windows.Forms.Label lblFooter;
    private System.Windows.Forms.Timer tmrJam;
    private System.Windows.Forms.SplitContainer splitTerjual;
    private System.Windows.Forms.Panel pnlCariProduk;
    private System.Windows.Forms.Label lblCariProduk;
    private System.Windows.Forms.TextBox txtCariProduk;
    private System.Windows.Forms.Label lblFilterKat;
    private System.Windows.Forms.ComboBox cmbFilterKat;
    private System.Windows.Forms.Button btnCariProduk;
    private System.Windows.Forms.DataGridView dgvProduk;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPKode;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPNama;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPSpek;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPHarga;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPStok;
    private System.Windows.Forms.Panel pnlKeranjang;
    private System.Windows.Forms.Label lblKeranjang;
    private System.Windows.Forms.Button btnHapusItem;
    private System.Windows.Forms.DataGridView dgvKeranjang;
    private System.Windows.Forms.DataGridViewTextBoxColumn colKNo;
    private System.Windows.Forms.DataGridViewTextBoxColumn colKKode;
    private System.Windows.Forms.DataGridViewTextBoxColumn colKNama;
    private System.Windows.Forms.DataGridViewTextBoxColumn colKSpek;
    private System.Windows.Forms.DataGridViewTextBoxColumn colKSerial;
    private System.Windows.Forms.DataGridViewTextBoxColumn colKHarga;
    private System.Windows.Forms.DataGridViewTextBoxColumn colKGaransi;
    private System.Windows.Forms.GroupBox grpMetode;
    private System.Windows.Forms.FlowLayoutPanel flpMetode;
    private System.Windows.Forms.RadioButton rdoTunai;
    private System.Windows.Forms.RadioButton rdoTransfer;
    private System.Windows.Forms.RadioButton rdoQRIS;
    private System.Windows.Forms.RadioButton rdoKartuDebit;
    private System.Windows.Forms.RadioButton rdoKartuKredit;
    private System.Windows.Forms.GroupBox grpBayar;
    private System.Windows.Forms.FlowLayoutPanel flpBayar;
    private System.Windows.Forms.Label lblSubtotalTag;
    private System.Windows.Forms.Label lblSubtotal;
    private System.Windows.Forms.Label lblDiskonTag;
    private System.Windows.Forms.NumericUpDown numDiskon;
    private System.Windows.Forms.Label lblPpnTag;
    private System.Windows.Forms.Label lblPpn;
    private System.Windows.Forms.Label lblTotalTag;
    private System.Windows.Forms.Label lblTotal;
    private System.Windows.Forms.Button btnBayar;
    private System.Windows.Forms.Button btnReset;
    private System.Windows.Forms.CheckBox chkCetak;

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
        this.splitTerjual = new System.Windows.Forms.SplitContainer();
        this.dgvProduk = new System.Windows.Forms.DataGridView();
        this.colPKode = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colPNama = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colPSpek = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colPHarga = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colPStok = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.pnlCariProduk = new System.Windows.Forms.Panel();
        this.lblCariProduk = new System.Windows.Forms.Label();
        this.txtCariProduk = new System.Windows.Forms.TextBox();
        this.lblFilterKat = new System.Windows.Forms.Label();
        this.cmbFilterKat = new System.Windows.Forms.ComboBox();
        this.btnCariProduk = new System.Windows.Forms.Button();
        this.dgvKeranjang = new System.Windows.Forms.DataGridView();
        this.colKNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colKKode = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colKNama = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colKSpek = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colKSerial = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colKHarga = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colKGaransi = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.pnlKeranjang = new System.Windows.Forms.Panel();
        this.lblKeranjang = new System.Windows.Forms.Label();
        this.btnHapusItem = new System.Windows.Forms.Button();
        this.grpMetode = new System.Windows.Forms.GroupBox();
        this.flpMetode = new System.Windows.Forms.FlowLayoutPanel();
        this.rdoTunai = new System.Windows.Forms.RadioButton();
        this.rdoTransfer = new System.Windows.Forms.RadioButton();
        this.rdoQRIS = new System.Windows.Forms.RadioButton();
        this.rdoKartuDebit = new System.Windows.Forms.RadioButton();
        this.rdoKartuKredit = new System.Windows.Forms.RadioButton();
        this.grpBayar = new System.Windows.Forms.GroupBox();
        this.flpBayar = new System.Windows.Forms.FlowLayoutPanel();
        this.lblSubtotalTag = new System.Windows.Forms.Label();
        this.lblSubtotal = new System.Windows.Forms.Label();
        this.lblDiskonTag = new System.Windows.Forms.Label();
        this.numDiskon = new System.Windows.Forms.NumericUpDown();
        this.lblPpnTag = new System.Windows.Forms.Label();
        this.lblPpn = new System.Windows.Forms.Label();
        this.lblTotalTag = new System.Windows.Forms.Label();
        this.lblTotal = new System.Windows.Forms.Label();
        this.btnBayar = new System.Windows.Forms.Button();
        this.btnReset = new System.Windows.Forms.Button();
        this.chkCetak = new System.Windows.Forms.CheckBox();
        this.lblFooter = new System.Windows.Forms.Label();
        this.tmrJam = new System.Windows.Forms.Timer(this.components);
        this.pnlHeader.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.splitTerjual)).BeginInit();
        this.splitTerjual.Panel1.SuspendLayout();
        this.splitTerjual.Panel2.SuspendLayout();
        this.splitTerjual.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvProduk)).BeginInit();
        this.pnlCariProduk.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvKeranjang)).BeginInit();
        this.pnlKeranjang.SuspendLayout();
        this.grpMetode.SuspendLayout();
        this.flpMetode.SuspendLayout();
        this.grpBayar.SuspendLayout();
        this.flpBayar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numDiskon)).BeginInit();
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
        this.pnlHeader.Size = new System.Drawing.Size(1200, 56);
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
        this.lblJudul.Text = "Transaksi Penjualan";
        //
        // lblJam
        //
        this.lblJam.Font = new System.Drawing.Font("Segoe UI", 9.75F);
        this.lblJam.ForeColor = System.Drawing.Color.White;
        this.lblJam.Location = new System.Drawing.Point(800, 18);
        this.lblJam.Name = "lblJam";
        this.lblJam.Size = new System.Drawing.Size(388, 22);
        this.lblJam.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // dgvProduk
        //
        this.dgvProduk.AllowUserToAddRows = false;
        this.dgvProduk.AllowUserToDeleteRows = false;
        this.dgvProduk.AllowUserToResizeRows = false;
        this.dgvProduk.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvProduk.BackgroundColor = System.Drawing.Color.White;
        this.dgvProduk.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvProduk.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPKode, this.colPNama, this.colPSpek, this.colPHarga, this.colPStok});
        this.dgvProduk.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvProduk.MultiSelect = false;
        this.dgvProduk.Name = "dgvProduk";
        this.dgvProduk.ReadOnly = true;
        this.dgvProduk.RowHeadersVisible = false;
        this.dgvProduk.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvProduk.Size = new System.Drawing.Size(620, 676);
        this.dgvProduk.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProduk_CellDoubleClick);
        //
        // colPKode
        //
        this.colPKode.HeaderText = "Kode";
        this.colPKode.Name = "colPKode";
        this.colPKode.ReadOnly = true;
        this.colPKode.FillWeight = 10F;
        //
        // colPNama
        //
        this.colPNama.HeaderText = "Nama Produk";
        this.colPNama.Name = "colPNama";
        this.colPNama.ReadOnly = true;
        this.colPNama.FillWeight = 26F;
        //
        // colPSpek
        //
        this.colPSpek.HeaderText = "Spesifikasi";
        this.colPSpek.Name = "colPSpek";
        this.colPSpek.ReadOnly = true;
        this.colPSpek.FillWeight = 38F;
        //
        // colPHarga
        //
        this.colPHarga.HeaderText = "Harga";
        this.colPHarga.Name = "colPHarga";
        this.colPHarga.ReadOnly = true;
        this.colPHarga.FillWeight = 16F;
        //
        // colPStok
        //
        this.colPStok.HeaderText = "Stok";
        this.colPStok.Name = "colPStok";
        this.colPStok.ReadOnly = true;
        this.colPStok.FillWeight = 10F;
        //
        // pnlCariProduk
        //
        this.pnlCariProduk.Controls.Add(this.lblCariProduk);
        this.pnlCariProduk.Controls.Add(this.txtCariProduk);
        this.pnlCariProduk.Controls.Add(this.lblFilterKat);
        this.pnlCariProduk.Controls.Add(this.cmbFilterKat);
        this.pnlCariProduk.Controls.Add(this.btnCariProduk);
        this.pnlCariProduk.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlCariProduk.Name = "pnlCariProduk";
        this.pnlCariProduk.Size = new System.Drawing.Size(620, 40);
        //
        // lblCariProduk
        //
        this.lblCariProduk.Location = new System.Drawing.Point(8, 10);
        this.lblCariProduk.Name = "lblCariProduk";
        this.lblCariProduk.Size = new System.Drawing.Size(60, 20);
        this.lblCariProduk.Text = "Cari:";
        //
        // txtCariProduk
        //
        this.txtCariProduk.Location = new System.Drawing.Point(68, 7);
        this.txtCariProduk.Name = "txtCariProduk";
        this.txtCariProduk.Size = new System.Drawing.Size(170, 25);
        this.txtCariProduk.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCariProduk_KeyDown);
        //
        // lblFilterKat
        //
        this.lblFilterKat.Location = new System.Drawing.Point(248, 10);
        this.lblFilterKat.Name = "lblFilterKat";
        this.lblFilterKat.Size = new System.Drawing.Size(60, 20);
        this.lblFilterKat.Text = "Kategori:";
        //
        // cmbFilterKat
        //
        this.cmbFilterKat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbFilterKat.Location = new System.Drawing.Point(312, 7);
        this.cmbFilterKat.Name = "cmbFilterKat";
        this.cmbFilterKat.Size = new System.Drawing.Size(150, 25);
        this.cmbFilterKat.SelectedIndexChanged += new System.EventHandler(this.cmbFilterKat_SelectedIndexChanged);
        //
        // btnCariProduk
        //
        this.btnCariProduk.Location = new System.Drawing.Point(470, 6);
        this.btnCariProduk.Name = "btnCariProduk";
        this.btnCariProduk.Size = new System.Drawing.Size(96, 27);
        this.btnCariProduk.Text = "Cari Produk";
        this.btnCariProduk.UseVisualStyleBackColor = true;
        this.btnCariProduk.Click += new System.EventHandler(this.btnCariProduk_Click);
        //
        // splitTerjual
        //
        this.splitTerjual.Dock = System.Windows.Forms.DockStyle.Fill;
        this.splitTerjual.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
        this.splitTerjual.Location = new System.Drawing.Point(0, 56);
        this.splitTerjual.Name = "splitTerjual";
        //
        // splitTerjual.Panel1
        //
        this.splitTerjual.Panel1.Controls.Add(this.dgvProduk);
        this.splitTerjual.Panel1.Controls.Add(this.pnlCariProduk);
        //
        // splitTerjual.Panel2
        //
        this.splitTerjual.Panel2.Controls.Add(this.dgvKeranjang);
        this.splitTerjual.Panel2.Controls.Add(this.grpMetode);
        this.splitTerjual.Panel2.Controls.Add(this.grpBayar);
        this.splitTerjual.Panel2.Controls.Add(this.pnlKeranjang);
        this.splitTerjual.Panel2MinSize = 540;
        this.splitTerjual.Size = new System.Drawing.Size(1200, 720);
        this.splitTerjual.SplitterDistance = 652;
        //
        // dgvKeranjang
        //
        this.dgvKeranjang.AllowUserToAddRows = false;
        this.dgvKeranjang.AllowUserToDeleteRows = false;
        this.dgvKeranjang.AllowUserToResizeRows = false;
        this.dgvKeranjang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvKeranjang.BackgroundColor = System.Drawing.Color.White;
        this.dgvKeranjang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvKeranjang.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colKNo, this.colKKode, this.colKNama, this.colKSpek,
            this.colKSerial, this.colKHarga, this.colKGaransi});
        this.dgvKeranjang.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvKeranjang.MultiSelect = false;
        this.dgvKeranjang.Name = "dgvKeranjang";
        this.dgvKeranjang.ReadOnly = true;
        this.dgvKeranjang.RowHeadersVisible = false;
        this.dgvKeranjang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvKeranjang.Size = new System.Drawing.Size(540, 402);
        this.dgvKeranjang.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvKeranjang_CellClick);
        //
        // colKNo
        //
        this.colKNo.HeaderText = "No";
        this.colKNo.Name = "colKNo";
        this.colKNo.ReadOnly = true;
        this.colKNo.FillWeight = 6F;
        //
        // colKKode
        //
        this.colKKode.HeaderText = "Kode";
        this.colKKode.Name = "colKKode";
        this.colKKode.ReadOnly = true;
        this.colKKode.FillWeight = 11F;
        //
        // colKNama
        //
        this.colKNama.HeaderText = "Nama";
        this.colKNama.Name = "colKNama";
        this.colKNama.ReadOnly = true;
        this.colKNama.FillWeight = 24F;
        //
        // colKSpek
        //
        this.colKSpek.HeaderText = "Spesifikasi";
        this.colKSpek.Name = "colKSpek";
        this.colKSpek.ReadOnly = true;
        this.colKSpek.FillWeight = 24F;
        //
        // colKSerial
        //
        this.colKSerial.HeaderText = "Serial";
        this.colKSerial.Name = "colKSerial";
        this.colKSerial.ReadOnly = true;
        this.colKSerial.FillWeight = 15F;
        //
        // colKHarga
        //
        this.colKHarga.HeaderText = "Harga";
        this.colKHarga.Name = "colKHarga";
        this.colKHarga.ReadOnly = true;
        this.colKHarga.FillWeight = 14F;
        //
        // colKGaransi
        //
        this.colKGaransi.HeaderText = "Garansi s/d";
        this.colKGaransi.Name = "colKGaransi";
        this.colKGaransi.ReadOnly = true;
        this.colKGaransi.FillWeight = 14F;
        //
        // pnlKeranjang
        //
        this.pnlKeranjang.Controls.Add(this.lblKeranjang);
        this.pnlKeranjang.Controls.Add(this.btnHapusItem);
        this.pnlKeranjang.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlKeranjang.Name = "pnlKeranjang";
        this.pnlKeranjang.Size = new System.Drawing.Size(540, 34);
        //
        // lblKeranjang
        //
        this.lblKeranjang.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblKeranjang.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
        this.lblKeranjang.Location = new System.Drawing.Point(8, 7);
        this.lblKeranjang.Name = "lblKeranjang";
        this.lblKeranjang.Size = new System.Drawing.Size(300, 20);
        this.lblKeranjang.Text = "Keranjang (0 unit)";
        //
        // btnHapusItem
        //
        this.btnHapusItem.Enabled = false;
        this.btnHapusItem.Location = new System.Drawing.Point(432, 4);
        this.btnHapusItem.Name = "btnHapusItem";
        this.btnHapusItem.Size = new System.Drawing.Size(104, 26);
        this.btnHapusItem.Text = "Hapus Item";
        this.btnHapusItem.UseVisualStyleBackColor = true;
        this.btnHapusItem.Click += new System.EventHandler(this.btnHapusItem_Click);
        //
        // grpMetode
        //
        this.grpMetode.Controls.Add(this.flpMetode);
        this.grpMetode.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.grpMetode.Name = "grpMetode";
        this.grpMetode.Size = new System.Drawing.Size(540, 92);
        this.grpMetode.Text = "Metode Pembayaran";
        //
        // flpMetode
        //
        this.flpMetode.Controls.Add(this.rdoTunai);
        this.flpMetode.Controls.Add(this.rdoTransfer);
        this.flpMetode.Controls.Add(this.rdoQRIS);
        this.flpMetode.Controls.Add(this.rdoKartuDebit);
        this.flpMetode.Controls.Add(this.rdoKartuKredit);
        this.flpMetode.Location = new System.Drawing.Point(8, 20);
        this.flpMetode.Name = "flpMetode";
        this.flpMetode.Size = new System.Drawing.Size(524, 64);
        this.flpMetode.WrapContents = true;
        //
        // rdoTunai
        //
        this.rdoTunai.Checked = true;
        this.rdoTunai.Location = new System.Drawing.Point(3, 3);
        this.rdoTunai.Name = "rdoTunai";
        this.rdoTunai.Size = new System.Drawing.Size(100, 24);
        this.rdoTunai.TabIndex = 0;
        this.rdoTunai.TabStop = true;
        this.rdoTunai.Text = "Tunai";
        this.rdoTunai.CheckedChanged += new System.EventHandler(this.rdoMetode_CheckedChanged);
        //
        // rdoTransfer
        //
        this.rdoTransfer.Location = new System.Drawing.Point(109, 3);
        this.rdoTransfer.Name = "rdoTransfer";
        this.rdoTransfer.Size = new System.Drawing.Size(100, 24);
        this.rdoTransfer.TabIndex = 1;
        this.rdoTransfer.Text = "Transfer";
        this.rdoTransfer.CheckedChanged += new System.EventHandler(this.rdoMetode_CheckedChanged);
        //
        // rdoQRIS
        //
        this.rdoQRIS.Location = new System.Drawing.Point(215, 3);
        this.rdoQRIS.Name = "rdoQRIS";
        this.rdoQRIS.Size = new System.Drawing.Size(100, 24);
        this.rdoQRIS.TabIndex = 2;
        this.rdoQRIS.Text = "QRIS";
        this.rdoQRIS.CheckedChanged += new System.EventHandler(this.rdoMetode_CheckedChanged);
        //
        // rdoKartuDebit
        //
        this.rdoKartuDebit.Location = new System.Drawing.Point(321, 3);
        this.rdoKartuDebit.Name = "rdoKartuDebit";
        this.rdoKartuDebit.Size = new System.Drawing.Size(110, 24);
        this.rdoKartuDebit.TabIndex = 3;
        this.rdoKartuDebit.Text = "Kartu Debit";
        this.rdoKartuDebit.CheckedChanged += new System.EventHandler(this.rdoMetode_CheckedChanged);
        //
        // rdoKartuKredit
        //
        this.rdoKartuKredit.Location = new System.Drawing.Point(3, 33);
        this.rdoKartuKredit.Name = "rdoKartuKredit";
        this.rdoKartuKredit.Size = new System.Drawing.Size(110, 24);
        this.rdoKartuKredit.TabIndex = 4;
        this.rdoKartuKredit.Text = "Kartu Kredit";
        this.rdoKartuKredit.CheckedChanged += new System.EventHandler(this.rdoMetode_CheckedChanged);
        //
        // grpBayar
        //
        this.grpBayar.Controls.Add(this.flpBayar);
        this.grpBayar.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.grpBayar.Name = "grpBayar";
        this.grpBayar.Size = new System.Drawing.Size(540, 136);
        this.grpBayar.Text = "Ringkasan Pembayaran";
        //
        // flpBayar
        //
        this.flpBayar.Controls.Add(this.lblSubtotalTag);
        this.flpBayar.Controls.Add(this.lblSubtotal);
        this.flpBayar.Controls.Add(this.lblDiskonTag);
        this.flpBayar.Controls.Add(this.numDiskon);
        this.flpBayar.Controls.Add(this.lblPpnTag);
        this.flpBayar.Controls.Add(this.lblPpn);
        this.flpBayar.Controls.Add(this.lblTotalTag);
        this.flpBayar.Controls.Add(this.lblTotal);
        this.flpBayar.Controls.Add(this.btnBayar);
        this.flpBayar.Controls.Add(this.btnReset);
        this.flpBayar.Controls.Add(this.chkCetak);
        this.flpBayar.SetFlowBreak(this.numDiskon, true);
        this.flpBayar.SetFlowBreak(this.lblTotal, true);
        this.flpBayar.Location = new System.Drawing.Point(8, 20);
        this.flpBayar.Name = "flpBayar";
        this.flpBayar.Size = new System.Drawing.Size(524, 108);
        this.flpBayar.WrapContents = true;
        //
        // lblSubtotalTag
        //
        this.lblSubtotalTag.ForeColor = System.Drawing.Color.FromArgb(97, 97, 97);
        this.lblSubtotalTag.Location = new System.Drawing.Point(3, 0);
        this.lblSubtotalTag.Name = "lblSubtotalTag";
        this.lblSubtotalTag.Size = new System.Drawing.Size(90, 24);
        this.lblSubtotalTag.Text = "Subtotal";
        //
        // lblSubtotal
        //
        this.lblSubtotal.Location = new System.Drawing.Point(99, 0);
        this.lblSubtotal.Name = "lblSubtotal";
        this.lblSubtotal.Size = new System.Drawing.Size(140, 24);
        this.lblSubtotal.Text = "Rp 0";
        this.lblSubtotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // lblDiskonTag
        //
        this.lblDiskonTag.ForeColor = System.Drawing.Color.FromArgb(97, 97, 97);
        this.lblDiskonTag.Location = new System.Drawing.Point(245, 0);
        this.lblDiskonTag.Name = "lblDiskonTag";
        this.lblDiskonTag.Size = new System.Drawing.Size(80, 24);
        this.lblDiskonTag.Text = "Diskon %";
        //
        // numDiskon
        //
        this.numDiskon.Location = new System.Drawing.Point(331, 0);
        this.numDiskon.Maximum = new decimal(new int[] { 25, 0, 0, 0 });
        this.numDiskon.Name = "numDiskon";
        this.numDiskon.Size = new System.Drawing.Size(70, 25);
        this.numDiskon.TabIndex = 1;
        this.numDiskon.ValueChanged += new System.EventHandler(this.numDiskon_ValueChanged);
        //
        // lblPpnTag
        //
        this.lblPpnTag.ForeColor = System.Drawing.Color.FromArgb(97, 97, 97);
        this.lblPpnTag.Location = new System.Drawing.Point(3, 30);
        this.lblPpnTag.Name = "lblPpnTag";
        this.lblPpnTag.Size = new System.Drawing.Size(90, 24);
        this.lblPpnTag.Text = "PPN 11%";
        //
        // lblPpn
        //
        this.lblPpn.Location = new System.Drawing.Point(99, 30);
        this.lblPpn.Name = "lblPpn";
        this.lblPpn.Size = new System.Drawing.Size(140, 24);
        this.lblPpn.Text = "Rp 0";
        this.lblPpn.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // lblTotalTag
        //
        this.lblTotalTag.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
        this.lblTotalTag.Location = new System.Drawing.Point(245, 28);
        this.lblTotalTag.Name = "lblTotalTag";
        this.lblTotalTag.Size = new System.Drawing.Size(80, 26);
        this.lblTotalTag.Text = "TOTAL";
        //
        // lblTotal
        //
        this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold);
        this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(255, 111, 0);
        this.lblTotal.Location = new System.Drawing.Point(331, 26);
        this.lblTotal.Name = "lblTotal";
        this.lblTotal.Size = new System.Drawing.Size(190, 30);
        this.lblTotal.Text = "Rp 0";
        this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // btnBayar
        //
        this.btnBayar.BackColor = System.Drawing.Color.FromArgb(255, 111, 0);
        this.btnBayar.ForeColor = System.Drawing.Color.White;
        this.btnBayar.Location = new System.Drawing.Point(3, 63);
        this.btnBayar.Name = "btnBayar";
        this.btnBayar.Size = new System.Drawing.Size(120, 34);
        this.btnBayar.Text = "BAYAR";
        this.btnBayar.UseVisualStyleBackColor = false;
        this.btnBayar.Click += new System.EventHandler(this.btnBayar_Click);
        //
        // btnReset
        //
        this.btnReset.Location = new System.Drawing.Point(129, 63);
        this.btnReset.Name = "btnReset";
        this.btnReset.Size = new System.Drawing.Size(110, 34);
        this.btnReset.Text = "Reset Keranjang";
        this.btnReset.UseVisualStyleBackColor = true;
        this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
        //
        // chkCetak
        //
        this.chkCetak.Checked = true;
        this.chkCetak.CheckState = System.Windows.Forms.CheckState.Checked;
        this.chkCetak.Location = new System.Drawing.Point(245, 66);
        this.chkCetak.Name = "chkCetak";
        this.chkCetak.Size = new System.Drawing.Size(170, 24);
        this.chkCetak.Text = "Tampilkan struk";
        this.chkCetak.UseVisualStyleBackColor = true;
        this.chkCetak.CheckedChanged += new System.EventHandler(this.chkCetak_CheckedChanged);
        //
        // lblFooter
        //
        this.lblFooter.BackColor = System.Drawing.Color.FromArgb(224, 224, 224);
        this.lblFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(97, 97, 97);
        this.lblFooter.Name = "lblFooter";
        this.lblFooter.Size = new System.Drawing.Size(1200, 24);
        this.lblFooter.Text = "Footer";
        //
        // tmrJam
        //
        this.tmrJam.Interval = 1000;
        this.tmrJam.Tick += new System.EventHandler(this.tmrJam_Tick);
        //
        // FormTransaksi
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
        this.ClientSize = new System.Drawing.Size(1200, 800);
        this.Controls.Add(this.splitTerjual);
        this.Controls.Add(this.lblFooter);
        this.Controls.Add(this.pnlHeader);
        this.Name = "FormTransaksi";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Transaksi Penjualan";
        this.Load += new System.EventHandler(this.FormTransaksi_Load);
        this.pnlHeader.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvProduk)).EndInit();
        this.pnlCariProduk.ResumeLayout(false);
        this.pnlCariProduk.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvKeranjang)).EndInit();
        this.pnlKeranjang.ResumeLayout(false);
        this.grpMetode.ResumeLayout(false);
        this.flpMetode.ResumeLayout(false);
        this.grpBayar.ResumeLayout(false);
        this.flpBayar.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.numDiskon)).EndInit();
        this.splitTerjual.Panel1.ResumeLayout(false);
        this.splitTerjual.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.splitTerjual)).EndInit();
        this.splitTerjual.ResumeLayout(false);
        this.ResumeLayout(false);
    }
}
