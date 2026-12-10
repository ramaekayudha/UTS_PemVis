namespace SpecPOS.Forms;

partial class FormRiwayat
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.PictureBox picLogo;
    private System.Windows.Forms.Label lblInstitusi;
    private System.Windows.Forms.Label lblJudul;
    private System.Windows.Forms.Label lblJam;
    private System.Windows.Forms.Panel pnlFilter;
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
    private System.Windows.Forms.Timer tmrJam;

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
        this.pnlFilter = new System.Windows.Forms.Panel();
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
        this.tmrJam = new System.Windows.Forms.Timer(this.components);
        this.pnlHeader.SuspendLayout();
        this.pnlFilter.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvRiwayat)).BeginInit();
        this.ctxRiwayat.SuspendLayout();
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
        this.lblInstitusi.Size = new System.Drawing.Size(320, 18);
        this.lblInstitusi.Text = "UNIVERSITAS SIBER ASIA";
        //
        // lblJudul
        //
        this.lblJudul.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
        this.lblJudul.ForeColor = System.Drawing.Color.White;
        this.lblJudul.Location = new System.Drawing.Point(56, 27);
        this.lblJudul.Name = "lblJudul";
        this.lblJudul.Size = new System.Drawing.Size(420, 26);
        this.lblJudul.Text = "Riwayat Transaksi";
        //
        // lblJam
        //
        this.lblJam.Font = new System.Drawing.Font("Segoe UI", 9.75F);
        this.lblJam.ForeColor = System.Drawing.Color.White;
        this.lblJam.Location = new System.Drawing.Point(700, 18);
        this.lblJam.Name = "lblJam";
        this.lblJam.Size = new System.Drawing.Size(388, 22);
        this.lblJam.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // lblDari
        //
        this.lblDari.Location = new System.Drawing.Point(12, 16);
        this.lblDari.Name = "lblDari";
        this.lblDari.Size = new System.Drawing.Size(40, 22);
        this.lblDari.Text = "Dari:";
        //
        // dtpDari
        //
        this.dtpDari.CustomFormat = "dd-MM-yyyy";
        this.dtpDari.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
        this.dtpDari.Location = new System.Drawing.Point(56, 13);
        this.dtpDari.Name = "dtpDari";
        this.dtpDari.Size = new System.Drawing.Size(130, 25);
        this.dtpDari.ValueChanged += new System.EventHandler(this.dtpDari_ValueChanged);
        //
        // lblSampai
        //
        this.lblSampai.Location = new System.Drawing.Point(200, 16);
        this.lblSampai.Name = "lblSampai";
        this.lblSampai.Size = new System.Drawing.Size(56, 22);
        this.lblSampai.Text = "Sampai:";
        //
        // dtpSampai
        //
        this.dtpSampai.CustomFormat = "dd-MM-yyyy";
        this.dtpSampai.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
        this.dtpSampai.Location = new System.Drawing.Point(260, 13);
        this.dtpSampai.Name = "dtpSampai";
        this.dtpSampai.Size = new System.Drawing.Size(130, 25);
        this.dtpSampai.ValueChanged += new System.EventHandler(this.dtpSampai_ValueChanged);
        //
        // btnFilter
        //
        this.btnFilter.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
        this.btnFilter.ForeColor = System.Drawing.Color.White;
        this.btnFilter.Location = new System.Drawing.Point(402, 11);
        this.btnFilter.Name = "btnFilter";
        this.btnFilter.Size = new System.Drawing.Size(96, 29);
        this.btnFilter.Text = "Filter";
        this.btnFilter.UseVisualStyleBackColor = false;
        this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);
        //
        // btnRefresh
        //
        this.btnRefresh.Location = new System.Drawing.Point(504, 11);
        this.btnRefresh.Name = "btnRefresh";
        this.btnRefresh.Size = new System.Drawing.Size(96, 29);
        this.btnRefresh.Text = "Refresh";
        this.btnRefresh.UseVisualStyleBackColor = true;
        this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
        //
        // chkSukses
        //
        this.chkSukses.Checked = true;
        this.chkSukses.CheckState = System.Windows.Forms.CheckState.Checked;
        this.chkSukses.Location = new System.Drawing.Point(616, 14);
        this.chkSukses.Name = "chkSukses";
        this.chkSukses.Size = new System.Drawing.Size(200, 24);
        this.chkSukses.Text = "Hanya transaksi Sukses";
        this.chkSukses.CheckedChanged += new System.EventHandler(this.chkSukses_CheckedChanged);
        //
        // lblRingkasan
        //
        this.lblRingkasan.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
        this.lblRingkasan.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
        this.lblRingkasan.Location = new System.Drawing.Point(12, 42);
        this.lblRingkasan.Name = "lblRingkasan";
        this.lblRingkasan.Size = new System.Drawing.Size(1076, 20);
        this.lblRingkasan.Text = "Ringkasan";
        //
        // pnlFilter
        //
        this.pnlFilter.Controls.Add(this.lblDari);
        this.pnlFilter.Controls.Add(this.dtpDari);
        this.pnlFilter.Controls.Add(this.lblSampai);
        this.pnlFilter.Controls.Add(this.dtpSampai);
        this.pnlFilter.Controls.Add(this.btnFilter);
        this.pnlFilter.Controls.Add(this.btnRefresh);
        this.pnlFilter.Controls.Add(this.chkSukses);
        this.pnlFilter.Controls.Add(this.lblRingkasan);
        this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlFilter.Name = "pnlFilter";
        this.pnlFilter.Size = new System.Drawing.Size(1100, 68);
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
        // tmrJam
        //
        this.tmrJam.Interval = 1000;
        this.tmrJam.Tick += new System.EventHandler(this.tmrJam_Tick);
        //
        // FormRiwayat
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
        this.ClientSize = new System.Drawing.Size(1100, 676);
        this.Controls.Add(this.dgvRiwayat);
        this.Controls.Add(this.pnlFilter);
        this.Controls.Add(this.lblFooter);
        this.Controls.Add(this.pnlHeader);
        this.Name = "FormRiwayat";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Riwayat Transaksi";
        this.Load += new System.EventHandler(this.FormRiwayat_Load);
        this.pnlHeader.ResumeLayout(false);
        this.pnlFilter.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvRiwayat)).EndInit();
        this.ctxRiwayat.ResumeLayout(false);
        this.ResumeLayout(false);
    }
}
