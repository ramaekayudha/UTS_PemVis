namespace RAF_Projects.Forms;

partial class UcTransaksi
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Label lblFooter;
    private System.Windows.Forms.SplitContainer splitTerjual;
    private System.Windows.Forms.TableLayoutPanel tlpCariProduk;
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
    private System.Windows.Forms.TableLayoutPanel tlpKeranjang;
    private System.Windows.Forms.Label lblKeranjang;
    private System.Windows.Forms.Panel pnlAksiKeranjang;
    private System.Windows.Forms.Panel pnlGarisKeranjang;
    private System.Windows.Forms.FlowLayoutPanel flpAksiKeranjang;
    private System.Windows.Forms.Button btnHapusItem;
    private System.Windows.Forms.Label lblPetunjukKeranjang;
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
    private System.Windows.Forms.TableLayoutPanel tlpBayar;
    private System.Windows.Forms.Label lblSubtotalTag;
    private System.Windows.Forms.Label lblSubtotal;
    private System.Windows.Forms.Label lblDiskonTag;
    private System.Windows.Forms.NumericUpDown numDiskon;
    private System.Windows.Forms.Label lblPpnTag;
    private System.Windows.Forms.Label lblPpn;
    private System.Windows.Forms.Label lblTotalTag;
    private System.Windows.Forms.Label lblTotal;
    private System.Windows.Forms.FlowLayoutPanel flpAksiBayar;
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
        this.splitTerjual = new System.Windows.Forms.SplitContainer();
        this.dgvProduk = new System.Windows.Forms.DataGridView();
        this.colPKode = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colPNama = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colPSpek = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colPHarga = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colPStok = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.tlpCariProduk = new System.Windows.Forms.TableLayoutPanel();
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
        this.tlpKeranjang = new System.Windows.Forms.TableLayoutPanel();
        this.lblKeranjang = new System.Windows.Forms.Label();
        this.pnlAksiKeranjang = new System.Windows.Forms.Panel();
        this.pnlGarisKeranjang = new System.Windows.Forms.Panel();
        this.flpAksiKeranjang = new System.Windows.Forms.FlowLayoutPanel();
        this.btnHapusItem = new System.Windows.Forms.Button();
        this.lblPetunjukKeranjang = new System.Windows.Forms.Label();
        this.grpMetode = new System.Windows.Forms.GroupBox();
        this.flpMetode = new System.Windows.Forms.FlowLayoutPanel();
        this.rdoTunai = new System.Windows.Forms.RadioButton();
        this.rdoTransfer = new System.Windows.Forms.RadioButton();
        this.rdoQRIS = new System.Windows.Forms.RadioButton();
        this.rdoKartuDebit = new System.Windows.Forms.RadioButton();
        this.rdoKartuKredit = new System.Windows.Forms.RadioButton();
        this.grpBayar = new System.Windows.Forms.GroupBox();
        this.tlpBayar = new System.Windows.Forms.TableLayoutPanel();
        this.lblSubtotalTag = new System.Windows.Forms.Label();
        this.lblSubtotal = new System.Windows.Forms.Label();
        this.lblDiskonTag = new System.Windows.Forms.Label();
        this.numDiskon = new System.Windows.Forms.NumericUpDown();
        this.lblPpnTag = new System.Windows.Forms.Label();
        this.lblPpn = new System.Windows.Forms.Label();
        this.lblTotalTag = new System.Windows.Forms.Label();
        this.lblTotal = new System.Windows.Forms.Label();
        this.flpAksiBayar = new System.Windows.Forms.FlowLayoutPanel();
        this.btnBayar = new System.Windows.Forms.Button();
        this.btnReset = new System.Windows.Forms.Button();
        this.chkCetak = new System.Windows.Forms.CheckBox();
        this.lblFooter = new System.Windows.Forms.Label();
        ((System.ComponentModel.ISupportInitialize)(this.splitTerjual)).BeginInit();
        this.splitTerjual.Panel1.SuspendLayout();
        this.splitTerjual.Panel2.SuspendLayout();
        this.splitTerjual.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvProduk)).BeginInit();
        this.tlpCariProduk.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvKeranjang)).BeginInit();
        this.tlpKeranjang.SuspendLayout();
        this.flpAksiKeranjang.SuspendLayout();
        this.grpMetode.SuspendLayout();
        this.flpMetode.SuspendLayout();
        this.grpBayar.SuspendLayout();
        this.tlpBayar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numDiskon)).BeginInit();
        this.flpAksiBayar.SuspendLayout();
        this.SuspendLayout();
        //
        // tlpCariProduk
        //
        this.tlpCariProduk.BackColor = System.Drawing.Color.White;
        this.tlpCariProduk.ColumnCount = 5;
        this.tlpCariProduk.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpCariProduk.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpCariProduk.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpCariProduk.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
        this.tlpCariProduk.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpCariProduk.Controls.Add(this.lblCariProduk, 0, 0);
        this.tlpCariProduk.Controls.Add(this.txtCariProduk, 1, 0);
        this.tlpCariProduk.Controls.Add(this.lblFilterKat, 2, 0);
        this.tlpCariProduk.Controls.Add(this.cmbFilterKat, 3, 0);
        this.tlpCariProduk.Controls.Add(this.btnCariProduk, 4, 0);
        this.tlpCariProduk.Dock = System.Windows.Forms.DockStyle.Top;
        this.tlpCariProduk.Name = "tlpCariProduk";
        this.tlpCariProduk.Padding = new System.Windows.Forms.Padding(8, 5, 8, 5);
        this.tlpCariProduk.RowCount = 1;
        this.tlpCariProduk.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpCariProduk.Size = new System.Drawing.Size(620, 42);
        //
        // lblCariProduk
        //
        this.lblCariProduk.Anchor = System.Windows.Forms.AnchorStyles.None;
        this.lblCariProduk.AutoSize = true;
        this.lblCariProduk.Name = "lblCariProduk";
        this.lblCariProduk.Text = "Cari produk:";
        //
        // txtCariProduk
        //
        this.txtCariProduk.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtCariProduk.Margin = new System.Windows.Forms.Padding(6, 3, 12, 3);
        this.txtCariProduk.Name = "txtCariProduk";
        this.txtCariProduk.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCariProduk_KeyDown);
        //
        // lblFilterKat
        //
        this.lblFilterKat.Anchor = System.Windows.Forms.AnchorStyles.None;
        this.lblFilterKat.AutoSize = true;
        this.lblFilterKat.Name = "lblFilterKat";
        this.lblFilterKat.Text = "Kategori:";
        //
        // cmbFilterKat
        //
        this.cmbFilterKat.Dock = System.Windows.Forms.DockStyle.Fill;
        this.cmbFilterKat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbFilterKat.Margin = new System.Windows.Forms.Padding(6, 3, 12, 3);
        this.cmbFilterKat.Name = "cmbFilterKat";
        this.cmbFilterKat.SelectedIndexChanged += new System.EventHandler(this.cmbFilterKat_SelectedIndexChanged);
        //
        // btnCariProduk
        //
        this.btnCariProduk.Anchor = System.Windows.Forms.AnchorStyles.None;
        this.btnCariProduk.Name = "btnCariProduk";
        this.btnCariProduk.Size = new System.Drawing.Size(104, 28);
        this.btnCariProduk.Text = "Cari Produk";
        this.btnCariProduk.UseVisualStyleBackColor = true;
        this.btnCariProduk.Click += new System.EventHandler(this.btnCariProduk_Click);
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
        this.dgvProduk.Margin = new System.Windows.Forms.Padding(8, 6, 8, 8);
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
        // splitTerjual
        //
        this.splitTerjual.Dock = System.Windows.Forms.DockStyle.Fill;
        this.splitTerjual.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
        this.splitTerjual.Name = "splitTerjual";
        //
        // splitTerjual.Panel1
        //
        this.splitTerjual.Panel1.Controls.Add(this.dgvProduk);
        this.splitTerjual.Panel1.Controls.Add(this.tlpCariProduk);
        //
        // splitTerjual.Panel2
        //
        this.splitTerjual.Panel2.Controls.Add(this.dgvKeranjang);
        this.splitTerjual.Panel2.Controls.Add(this.tlpKeranjang);
        this.splitTerjual.Panel2.Controls.Add(this.pnlAksiKeranjang);
        this.splitTerjual.Panel2.Controls.Add(this.grpMetode);
        this.splitTerjual.Panel2.Controls.Add(this.grpBayar);
        // Jarak kanan agar tabel keranjang tidak menempel tepi jendela dan
        // kolom terakhir tetap terbaca utuh.
        this.splitTerjual.Panel2.Padding = new System.Windows.Forms.Padding(0, 0, 12, 0);
        this.splitTerjual.Panel2MinSize = 540;
        this.splitTerjual.Size = new System.Drawing.Size(1200, 720);
        // Panel1 dikecilkan supaya Panel2 (keranjang + pembayaran) mendapat lebar lebih
        // besar: kolom Spesifikasi dan Serial tidak lagi terpotong.
        this.splitTerjual.SplitterDistance = 436;
        //
        // tlpKeranjang
        //
        this.tlpKeranjang.BackColor = System.Drawing.Color.White;
        this.tlpKeranjang.ColumnCount = 1;
        this.tlpKeranjang.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpKeranjang.Controls.Add(this.lblKeranjang, 0, 0);
        this.tlpKeranjang.Dock = System.Windows.Forms.DockStyle.Top;
        this.tlpKeranjang.Name = "tlpKeranjang";
        this.tlpKeranjang.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        this.tlpKeranjang.RowCount = 1;
        this.tlpKeranjang.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpKeranjang.Size = new System.Drawing.Size(540, 32);
        //
        // lblKeranjang
        //
        this.lblKeranjang.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblKeranjang.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblKeranjang.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
        this.lblKeranjang.Name = "lblKeranjang";
        this.lblKeranjang.Text = "Keranjang (0 unit)";
        this.lblKeranjang.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // pnlAksiKeranjang
        //
        // Panel khusus untuk baris aksi keranjang. Dipasang Dock = Bottom dengan
        // margin yang sama seperti grid, sehingga tombol "Hapus Item" dan teks
        // petunjuk rapi menempel pada lebar tabel dan tidak melayang di atas
        // ringkasan pembayaran.
        this.pnlAksiKeranjang.BackColor = System.Drawing.Color.White;
        this.pnlAksiKeranjang.Controls.Add(this.flpAksiKeranjang);
        this.pnlAksiKeranjang.Controls.Add(this.pnlGarisKeranjang);
        this.pnlAksiKeranjang.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.pnlAksiKeranjang.Margin = new System.Windows.Forms.Padding(8, 0, 8, 6);
        this.pnlAksiKeranjang.Name = "pnlAksiKeranjang";
        this.pnlAksiKeranjang.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
        this.pnlAksiKeranjang.Size = new System.Drawing.Size(744, 40);
        //
        // pnlGarisKeranjang
        //
        this.pnlGarisKeranjang.BackColor = System.Drawing.Color.FromArgb(224, 224, 224);
        this.pnlGarisKeranjang.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlGarisKeranjang.Location = new System.Drawing.Point(0, 0);
        this.pnlGarisKeranjang.Name = "pnlGarisKeranjang";
        this.pnlGarisKeranjang.Size = new System.Drawing.Size(744, 1);
        this.pnlGarisKeranjang.TabStop = false;
        //
        // flpAksiKeranjang
        //
        this.flpAksiKeranjang.Controls.Add(this.btnHapusItem);
        this.flpAksiKeranjang.Controls.Add(this.lblPetunjukKeranjang);
        this.flpAksiKeranjang.Dock = System.Windows.Forms.DockStyle.Fill;
        this.flpAksiKeranjang.Location = new System.Drawing.Point(0, 4);
        this.flpAksiKeranjang.Name = "flpAksiKeranjang";
        this.flpAksiKeranjang.Size = new System.Drawing.Size(744, 30);
        this.flpAksiKeranjang.WrapContents = false;
        //
        // btnHapusItem
        //
        this.btnHapusItem.Enabled = false;
        this.btnHapusItem.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
        this.btnHapusItem.Name = "btnHapusItem";
        this.btnHapusItem.Size = new System.Drawing.Size(104, 27);
        this.btnHapusItem.Text = "Hapus Item";
        this.btnHapusItem.UseVisualStyleBackColor = true;
        this.btnHapusItem.Click += new System.EventHandler(this.btnHapusItem_Click);
        //
        // lblPetunjukKeranjang
        //
        this.lblPetunjukKeranjang.AutoSize = true;
        this.lblPetunjukKeranjang.ForeColor = System.Drawing.Color.FromArgb(97, 97, 97);
        this.lblPetunjukKeranjang.Margin = new System.Windows.Forms.Padding(0, 7, 0, 0);
        this.lblPetunjukKeranjang.Name = "lblPetunjukKeranjang";
        this.lblPetunjukKeranjang.Text = "Pilih baris untuk menghapus item.";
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
        this.dgvKeranjang.Margin = new System.Windows.Forms.Padding(8, 6, 8, 6);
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
        this.colKNo.FillWeight = 5F;
        //
        // colKKode
        //
        this.colKKode.HeaderText = "Kode";
        this.colKKode.Name = "colKKode";
        this.colKKode.ReadOnly = true;
        this.colKKode.FillWeight = 9F;
        //
        // colKNama
        //
        this.colKNama.HeaderText = "Nama";
        this.colKNama.Name = "colKNama";
        this.colKNama.ReadOnly = true;
        this.colKNama.FillWeight = 18F;
        //
        // colKSpek
        //
        this.colKSpek.HeaderText = "Spesifikasi";
        this.colKSpek.Name = "colKSpek";
        this.colKSpek.ReadOnly = true;
        this.colKSpek.FillWeight = 26F;
        //
        // colKSerial
        //
        this.colKSerial.HeaderText = "Serial";
        this.colKSerial.Name = "colKSerial";
        this.colKSerial.ReadOnly = true;
        this.colKSerial.FillWeight = 16F;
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
        this.colKGaransi.FillWeight = 12F;
        //
        // grpMetode
        //
        this.grpMetode.Controls.Add(this.flpMetode);
        this.grpMetode.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.grpMetode.Name = "grpMetode";
        this.grpMetode.Padding = new System.Windows.Forms.Padding(10, 2, 10, 8);
        this.grpMetode.Size = new System.Drawing.Size(540, 84);
        this.grpMetode.TabStop = false;
        this.grpMetode.Text = "Metode Pembayaran";
        //
        // flpMetode
        //
        this.flpMetode.Controls.Add(this.rdoTunai);
        this.flpMetode.Controls.Add(this.rdoTransfer);
        this.flpMetode.Controls.Add(this.rdoQRIS);
        this.flpMetode.Controls.Add(this.rdoKartuDebit);
        this.flpMetode.Controls.Add(this.rdoKartuKredit);
        this.flpMetode.Dock = System.Windows.Forms.DockStyle.Fill;
        this.flpMetode.Name = "flpMetode";
        this.flpMetode.WrapContents = true;
        //
        // rdoTunai
        //
        this.rdoTunai.AutoSize = true;
        this.rdoTunai.Checked = true;
        this.rdoTunai.Name = "rdoTunai";
        this.rdoTunai.TabIndex = 0;
        this.rdoTunai.TabStop = true;
        this.rdoTunai.Text = "Tunai";
        this.rdoTunai.CheckedChanged += new System.EventHandler(this.rdoMetode_CheckedChanged);
        //
        // rdoTransfer
        //
        this.rdoTransfer.AutoSize = true;
        this.rdoTransfer.Name = "rdoTransfer";
        this.rdoTransfer.TabIndex = 1;
        this.rdoTransfer.Text = "Transfer";
        this.rdoTransfer.CheckedChanged += new System.EventHandler(this.rdoMetode_CheckedChanged);
        //
        // rdoQRIS
        //
        this.rdoQRIS.AutoSize = true;
        this.rdoQRIS.Name = "rdoQRIS";
        this.rdoQRIS.TabIndex = 2;
        this.rdoQRIS.Text = "QRIS";
        this.rdoQRIS.CheckedChanged += new System.EventHandler(this.rdoMetode_CheckedChanged);
        //
        // rdoKartuDebit
        //
        this.rdoKartuDebit.AutoSize = true;
        this.rdoKartuDebit.Name = "rdoKartuDebit";
        this.rdoKartuDebit.TabIndex = 3;
        this.rdoKartuDebit.Text = "Kartu Debit";
        this.rdoKartuDebit.CheckedChanged += new System.EventHandler(this.rdoMetode_CheckedChanged);
        //
        // rdoKartuKredit
        //
        this.rdoKartuKredit.AutoSize = true;
        this.rdoKartuKredit.Name = "rdoKartuKredit";
        this.rdoKartuKredit.TabIndex = 4;
        this.rdoKartuKredit.Text = "Kartu Kredit";
        this.rdoKartuKredit.CheckedChanged += new System.EventHandler(this.rdoMetode_CheckedChanged);
        //
        // grpBayar
        //
        this.grpBayar.Controls.Add(this.tlpBayar);
        this.grpBayar.Controls.Add(this.flpAksiBayar);
        this.grpBayar.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.grpBayar.Name = "grpBayar";
        this.grpBayar.Padding = new System.Windows.Forms.Padding(12, 2, 12, 6);
        this.grpBayar.Size = new System.Drawing.Size(540, 250);
        this.grpBayar.TabStop = false;
        this.grpBayar.Text = "Ringkasan Pembayaran";
        //
        // tlpBayar — dua kolom: label kiri rata kiri, nilai kanan rata kanan
        // Kolom kiri lebarnya tetap (Absolute) dan kolom kanan memakai Percent 100,
        // sehingga nilai Subtotal / Diskon / PPN / TOTAL selalu rata kanan perfectly.
        this.tlpBayar.AutoSize = true;
        this.tlpBayar.ColumnCount = 2;
        this.tlpBayar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
        this.tlpBayar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpBayar.Controls.Add(this.lblSubtotalTag, 0, 0);
        this.tlpBayar.Controls.Add(this.lblSubtotal, 1, 0);
        this.tlpBayar.Controls.Add(this.lblDiskonTag, 0, 1);
        this.tlpBayar.Controls.Add(this.numDiskon, 1, 1);
        this.tlpBayar.Controls.Add(this.lblPpnTag, 0, 2);
        this.tlpBayar.Controls.Add(this.lblPpn, 1, 2);
        this.tlpBayar.Controls.Add(this.lblTotalTag, 0, 3);
        this.tlpBayar.Controls.Add(this.lblTotal, 1, 3);
        this.tlpBayar.Dock = System.Windows.Forms.DockStyle.Top;
        this.tlpBayar.Name = "tlpBayar";
        this.tlpBayar.RowCount = 4;
        this.tlpBayar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpBayar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpBayar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpBayar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpBayar.Size = new System.Drawing.Size(744, 150);
        //
        // lblSubtotalTag
        //
        this.lblSubtotalTag.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblSubtotalTag.AutoSize = true;
        this.lblSubtotalTag.ForeColor = System.Drawing.Color.FromArgb(97, 97, 97);
        this.lblSubtotalTag.Margin = new System.Windows.Forms.Padding(0, 6, 0, 6);
        this.lblSubtotalTag.Name = "lblSubtotalTag";
        this.lblSubtotalTag.Text = "Subtotal";
        this.lblSubtotalTag.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // lblSubtotal
        //
        this.lblSubtotal.Anchor = System.Windows.Forms.AnchorStyles.Right;
        this.lblSubtotal.AutoSize = false;
        this.lblSubtotal.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblSubtotal.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
        this.lblSubtotal.Margin = new System.Windows.Forms.Padding(0, 6, 0, 6);
        this.lblSubtotal.Name = "lblSubtotal";
        this.lblSubtotal.Size = new System.Drawing.Size(560, 20);
        this.lblSubtotal.Text = "Rp 0";
        this.lblSubtotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // lblDiskonTag
        //
        this.lblDiskonTag.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblDiskonTag.AutoSize = true;
        this.lblDiskonTag.ForeColor = System.Drawing.Color.FromArgb(97, 97, 97);
        this.lblDiskonTag.Margin = new System.Windows.Forms.Padding(0, 6, 0, 6);
        this.lblDiskonTag.Name = "lblDiskonTag";
        this.lblDiskonTag.Text = "Diskon %";
        this.lblDiskonTag.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // numDiskon
        //
        this.numDiskon.Anchor = System.Windows.Forms.AnchorStyles.Right;
        this.numDiskon.Maximum = new decimal(new int[] { 25, 0, 0, 0 });
        this.numDiskon.Name = "numDiskon";
        this.numDiskon.Size = new System.Drawing.Size(80, 25);
        this.numDiskon.TabIndex = 1;
        this.numDiskon.ThousandsSeparator = true;
        this.numDiskon.ValueChanged += new System.EventHandler(this.numDiskon_ValueChanged);
        //
        // lblPpnTag
        //
        this.lblPpnTag.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblPpnTag.AutoSize = true;
        this.lblPpnTag.ForeColor = System.Drawing.Color.FromArgb(97, 97, 97);
        this.lblPpnTag.Margin = new System.Windows.Forms.Padding(0, 6, 0, 6);
        this.lblPpnTag.Name = "lblPpnTag";
        this.lblPpnTag.Text = "PPN 11%";
        this.lblPpnTag.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // lblPpn
        //
        this.lblPpn.Anchor = System.Windows.Forms.AnchorStyles.Right;
        this.lblPpn.AutoSize = false;
        this.lblPpn.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblPpn.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
        this.lblPpn.Margin = new System.Windows.Forms.Padding(0, 6, 0, 6);
        this.lblPpn.Name = "lblPpn";
        this.lblPpn.Size = new System.Drawing.Size(560, 20);
        this.lblPpn.Text = "Rp 0";
        this.lblPpn.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // lblTotalTag
        //
        this.lblTotalTag.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblTotalTag.AutoSize = true;
        this.lblTotalTag.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
        this.lblTotalTag.Margin = new System.Windows.Forms.Padding(0, 8, 0, 4);
        this.lblTotalTag.Name = "lblTotalTag";
        this.lblTotalTag.Text = "TOTAL";
        this.lblTotalTag.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // lblTotal
        //
        this.lblTotal.Anchor = System.Windows.Forms.AnchorStyles.Right;
        this.lblTotal.AutoSize = false;
        this.lblTotal.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold);
        this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(255, 111, 0);
        this.lblTotal.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
        this.lblTotal.Name = "lblTotal";
        this.lblTotal.Size = new System.Drawing.Size(560, 30);
        this.lblTotal.Text = "Rp 0";
        this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // flpAksiBayar
        //
        this.flpAksiBayar.Controls.Add(this.btnBayar);
        this.flpAksiBayar.Controls.Add(this.btnReset);
        this.flpAksiBayar.Controls.Add(this.chkCetak);
        this.flpAksiBayar.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.flpAksiBayar.Margin = new System.Windows.Forms.Padding(10);
        this.flpAksiBayar.Name = "flpAksiBayar";
        this.flpAksiBayar.Padding = new System.Windows.Forms.Padding(0);
        this.flpAksiBayar.Size = new System.Drawing.Size(516, 50);
        this.flpAksiBayar.WrapContents = false;
        //
        // btnBayar
        //
        this.btnBayar.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
        this.btnBayar.ForeColor = System.Drawing.Color.White;
        this.btnBayar.Margin = new System.Windows.Forms.Padding(0, 8, 10, 0);
        this.btnBayar.Name = "btnBayar";
        this.btnBayar.Size = new System.Drawing.Size(120, 34);
        this.btnBayar.Text = "BAYAR";
        this.btnBayar.UseVisualStyleBackColor = false;
        this.btnBayar.Click += new System.EventHandler(this.btnBayar_Click);
        //
        // btnReset
        //
        this.btnReset.Margin = new System.Windows.Forms.Padding(0, 8, 10, 0);
        this.btnReset.Name = "btnReset";
        this.btnReset.Size = new System.Drawing.Size(110, 34);
        this.btnReset.Text = "Reset Keranjang";
        this.btnReset.UseVisualStyleBackColor = true;
        this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
        //
        // chkCetak
        //
        this.chkCetak.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.chkCetak.Checked = true;
        this.chkCetak.CheckState = System.Windows.Forms.CheckState.Checked;
        this.chkCetak.Margin = new System.Windows.Forms.Padding(14, 15, 3, 3);
        this.chkCetak.AutoSize = true;
        this.chkCetak.Name = "chkCetak";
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
        // UcTransaksi
        //
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
        this.Controls.Add(this.splitTerjual);
        this.Controls.Add(this.lblFooter);
        this.Name = "UcTransaksi";
        this.Load += new System.EventHandler(this.UcTransaksi_Load);
        ((System.ComponentModel.ISupportInitialize)(this.dgvProduk)).EndInit();
        this.tlpCariProduk.ResumeLayout(false);
        this.tlpCariProduk.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvKeranjang)).EndInit();
        this.tlpKeranjang.ResumeLayout(false);
        this.flpAksiKeranjang.ResumeLayout(false);
        this.flpAksiKeranjang.PerformLayout();
        this.grpMetode.ResumeLayout(false);
        this.flpMetode.ResumeLayout(false);
        this.grpBayar.ResumeLayout(false);
        this.tlpBayar.ResumeLayout(false);
        this.tlpBayar.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numDiskon)).EndInit();
        this.flpAksiBayar.ResumeLayout(false);
        this.flpAksiBayar.PerformLayout();
        this.splitTerjual.Panel1.ResumeLayout(false);
        this.splitTerjual.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.splitTerjual)).EndInit();
        this.splitTerjual.ResumeLayout(false);
        this.ResumeLayout(false);
    }
}
