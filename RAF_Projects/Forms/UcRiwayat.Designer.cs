namespace RAF_Projects.Forms;

partial class UcRiwayat
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.TableLayoutPanel tlpFilter;
    private System.Windows.Forms.Label lblDari;
    private System.Windows.Forms.DateTimePicker dtpDari;
    private System.Windows.Forms.Label lblSampai;
    private System.Windows.Forms.DateTimePicker dtpSampai;
    private System.Windows.Forms.Button btnFilter;
    private System.Windows.Forms.Button btnRefresh;
    private System.Windows.Forms.CheckBox chkSukses;
    private System.Windows.Forms.Label lblRingkasan;
    private System.Windows.Forms.DataGridView dgvRiwayat;
    private System.Windows.Forms.DataGridViewTextBoxColumn colNo;
    private System.Windows.Forms.DataGridViewTextBoxColumn colTanggal;
    private System.Windows.Forms.DataGridViewTextBoxColumn colItem;
    private System.Windows.Forms.DataGridViewTextBoxColumn colTotal;
    private System.Windows.Forms.DataGridViewTextBoxColumn colMetode;
    private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
    private System.Windows.Forms.ContextMenuStrip ctxRiwayat;
    private System.Windows.Forms.ToolStripMenuItem mnuLihatStruk;
    private System.Windows.Forms.ToolStripMenuItem mnuSalinNomor;
    private System.Windows.Forms.ToolStripSeparator mnuPemisah;
    private System.Windows.Forms.Label lblFooter;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.tlpFilter = new System.Windows.Forms.TableLayoutPanel();
        this.lblDari = new System.Windows.Forms.Label();
        this.dtpDari = new System.Windows.Forms.DateTimePicker();
        this.lblSampai = new System.Windows.Forms.Label();
        this.dtpSampai = new System.Windows.Forms.DateTimePicker();
        this.btnFilter = new System.Windows.Forms.Button();
        this.btnRefresh = new System.Windows.Forms.Button();
        this.chkSukses = new System.Windows.Forms.CheckBox();
        this.lblRingkasan = new System.Windows.Forms.Label();
        this.dgvRiwayat = new System.Windows.Forms.DataGridView();
        this.colNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colTanggal = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colItem = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colMetode = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.ctxRiwayat = new System.Windows.Forms.ContextMenuStrip(this.components);
        this.mnuLihatStruk = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuSalinNomor = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuPemisah = new System.Windows.Forms.ToolStripSeparator();
        this.lblFooter = new System.Windows.Forms.Label();
        this.tlpFilter.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvRiwayat)).BeginInit();
        this.ctxRiwayat.SuspendLayout();
        this.SuspendLayout();
        //
        // tlpFilter
        //
        this.tlpFilter.BackColor = System.Drawing.Color.White;
        this.tlpFilter.ColumnCount = 8;
        this.tlpFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        // Kolom Absolute membatasi lebar picker, jadi harus lebih lebar dari "dd-MM-yyyy" + tombol dropdown.
        this.tlpFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 152F));
        this.tlpFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 152F));
        this.tlpFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tlpFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpFilter.Controls.Add(this.lblDari, 0, 0);
        this.tlpFilter.Controls.Add(this.dtpDari, 1, 0);
        this.tlpFilter.Controls.Add(this.lblSampai, 2, 0);
        this.tlpFilter.Controls.Add(this.dtpSampai, 3, 0);
        this.tlpFilter.Controls.Add(this.btnFilter, 4, 0);
        this.tlpFilter.Controls.Add(this.btnRefresh, 5, 0);
        this.tlpFilter.Controls.Add(this.chkSukses, 6, 0);
        this.tlpFilter.Controls.Add(this.lblRingkasan, 0, 1);
        this.tlpFilter.Dock = System.Windows.Forms.DockStyle.Top;
        this.tlpFilter.Name = "tlpFilter";
        this.tlpFilter.Padding = new System.Windows.Forms.Padding(16, 8, 16, 6);
        this.tlpFilter.RowCount = 2;
        this.tlpFilter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
        this.tlpFilter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpFilter.Size = new System.Drawing.Size(1100, 74);
        //
        // lblDari
        //
        this.lblDari.Anchor = System.Windows.Forms.AnchorStyles.None;
        this.lblDari.Name = "lblDari";
        this.lblDari.AutoSize = true;
        this.lblDari.Text = "Dari:";
        //
        // dtpDari
        //
        this.dtpDari.Anchor = System.Windows.Forms.AnchorStyles.None;
        this.dtpDari.CustomFormat = "dd-MM-yyyy";
        this.dtpDari.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
        this.dtpDari.Name = "dtpDari";
        // 128 px memotong digit terakhir "dd-MM-yyyy" pada penskalaan DPI di atas 100%.
        this.dtpDari.Size = new System.Drawing.Size(150, 25);
        this.dtpDari.ValueChanged += new System.EventHandler(this.dtpDari_ValueChanged);
        //
        // lblSampai
        //
        this.lblSampai.Anchor = System.Windows.Forms.AnchorStyles.None;
        this.lblSampai.Margin = new System.Windows.Forms.Padding(12, 3, 3, 3);
        this.lblSampai.AutoSize = true;
        this.lblSampai.Name = "lblSampai";
        this.lblSampai.Text = "Sampai:";
        //
        // dtpSampai
        //
        this.dtpSampai.Anchor = System.Windows.Forms.AnchorStyles.None;
        this.dtpSampai.CustomFormat = "dd-MM-yyyy";
        this.dtpSampai.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
        this.dtpSampai.Name = "dtpSampai";
        this.dtpSampai.Size = new System.Drawing.Size(150, 25);
        this.dtpSampai.ValueChanged += new System.EventHandler(this.dtpSampai_ValueChanged);
        //
        // btnFilter
        //
        this.btnFilter.Anchor = System.Windows.Forms.AnchorStyles.None;
        this.btnFilter.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
        this.btnFilter.ForeColor = System.Drawing.Color.White;
        this.btnFilter.Margin = new System.Windows.Forms.Padding(12, 3, 3, 3);
        this.btnFilter.Name = "btnFilter";
        this.btnFilter.Size = new System.Drawing.Size(96, 29);
        this.btnFilter.Text = "Filter";
        this.btnFilter.UseVisualStyleBackColor = false;
        this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);
        //
        // btnRefresh
        //
        this.btnRefresh.Anchor = System.Windows.Forms.AnchorStyles.None;
        this.btnRefresh.Name = "btnRefresh";
        this.btnRefresh.Size = new System.Drawing.Size(96, 29);
        this.btnRefresh.Text = "Refresh";
        this.btnRefresh.UseVisualStyleBackColor = true;
        this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
        //
        // chkSukses
        //
        this.chkSukses.Anchor = System.Windows.Forms.AnchorStyles.None;
        this.chkSukses.Checked = true;
        this.chkSukses.CheckState = System.Windows.Forms.CheckState.Checked;
        this.chkSukses.Margin = new System.Windows.Forms.Padding(12, 3, 3, 3);
        this.chkSukses.AutoSize = true;
        this.chkSukses.Name = "chkSukses";
        this.chkSukses.Text = "Hanya transaksi Sukses";
        this.chkSukses.CheckedChanged += new System.EventHandler(this.chkSukses_CheckedChanged);
        //
        // lblRingkasan
        //
        this.lblRingkasan.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblRingkasan.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
        this.lblRingkasan.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
        this.lblRingkasan.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
        this.lblRingkasan.Name = "lblRingkasan";
        this.lblRingkasan.Text = "Ringkasan";
        this.lblRingkasan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.tlpFilter.SetColumnSpan(this.lblRingkasan, 8);
        //
        // dgvRiwayat
        //
        this.dgvRiwayat.AllowUserToAddRows = false;
        this.dgvRiwayat.AllowUserToDeleteRows = false;
        this.dgvRiwayat.AllowUserToResizeRows = false;
        this.dgvRiwayat.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvRiwayat.BackgroundColor = System.Drawing.Color.White;
        this.dgvRiwayat.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvRiwayat.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNo, this.colTanggal, this.colItem, this.colTotal, this.colMetode, this.colStatus});
        this.dgvRiwayat.ContextMenuStrip = this.ctxRiwayat;
        this.dgvRiwayat.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvRiwayat.Margin = new System.Windows.Forms.Padding(8, 8, 8, 8);
        this.dgvRiwayat.MultiSelect = false;
        this.dgvRiwayat.Name = "dgvRiwayat";
        this.dgvRiwayat.ReadOnly = true;
        this.dgvRiwayat.RowHeadersVisible = false;
        this.dgvRiwayat.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvRiwayat.Size = new System.Drawing.Size(1100, 528);
        this.dgvRiwayat.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRiwayat_CellDoubleClick);
        //
        // colNo
        //
        this.colNo.HeaderText = "No. Transaksi";
        this.colNo.Name = "colNo";
        this.colNo.ReadOnly = true;
        this.colNo.FillWeight = 26F;
        //
        // colTanggal
        //
        this.colTanggal.HeaderText = "Tanggal";
        this.colTanggal.Name = "colTanggal";
        this.colTanggal.ReadOnly = true;
        this.colTanggal.FillWeight = 24F;
        //
        // colItem
        //
        this.colItem.HeaderText = "Item";
        this.colItem.Name = "colItem";
        this.colItem.ReadOnly = true;
        this.colItem.FillWeight = 8F;
        //
        // colTotal
        //
        this.colTotal.HeaderText = "Total";
        this.colTotal.Name = "colTotal";
        this.colTotal.ReadOnly = true;
        this.colTotal.FillWeight = 18F;
        //
        // colMetode
        //
        this.colMetode.HeaderText = "Metode";
        this.colMetode.Name = "colMetode";
        this.colMetode.ReadOnly = true;
        this.colMetode.FillWeight = 12F;
        //
        // colStatus
        //
        this.colStatus.HeaderText = "Status";
        this.colStatus.Name = "colStatus";
        this.colStatus.ReadOnly = true;
        this.colStatus.FillWeight = 12F;
        //
        // ctxRiwayat
        //
        this.ctxRiwayat.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuLihatStruk, this.mnuPemisah, this.mnuSalinNomor});
        this.ctxRiwayat.Name = "ctxRiwayat";
        this.ctxRiwayat.Size = new System.Drawing.Size(220, 70);
        //
        // mnuLihatStruk
        //
        this.mnuLihatStruk.Name = "mnuLihatStruk";
        this.mnuLihatStruk.Size = new System.Drawing.Size(219, 22);
        this.mnuLihatStruk.Text = "Lihat Struk";
        this.mnuLihatStruk.Click += new System.EventHandler(this.mnuLihatStruk_Click);
        //
        // mnuPemisah
        //
        this.mnuPemisah.Name = "mnuPemisah";
        this.mnuPemisah.Size = new System.Drawing.Size(216, 6);
        //
        // mnuSalinNomor
        //
        this.mnuSalinNomor.Name = "mnuSalinNomor";
        this.mnuSalinNomor.Size = new System.Drawing.Size(219, 22);
        this.mnuSalinNomor.Text = "Salin Nomor Transaksi";
        this.mnuSalinNomor.Click += new System.EventHandler(this.mnuSalinNomor_Click);
        //
        // lblFooter
        //
        this.lblFooter.BackColor = System.Drawing.Color.FromArgb(224, 224, 224);
        this.lblFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(97, 97, 97);
        this.lblFooter.Name = "lblFooter";
        this.lblFooter.Size = new System.Drawing.Size(1100, 24);
        this.lblFooter.Text = "Footer";
        //
        // UcRiwayat
        //
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
        this.Controls.Add(this.dgvRiwayat);
        this.Controls.Add(this.lblFooter);
        this.Controls.Add(this.tlpFilter);
        this.Name = "UcRiwayat";
        this.Load += new System.EventHandler(this.UcRiwayat_Load);
        this.tlpFilter.ResumeLayout(false);
        this.tlpFilter.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvRiwayat)).EndInit();
        this.ctxRiwayat.ResumeLayout(false);
        this.ResumeLayout(false);
    }
}
