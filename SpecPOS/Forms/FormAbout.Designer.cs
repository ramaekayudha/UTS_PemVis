namespace SpecPOS.Forms;

partial class FormAbout
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.PictureBox picLogoHeader;
    private System.Windows.Forms.Label lblInstitusi;
    private System.Windows.Forms.Label lblJudul;
    private System.Windows.Forms.Label lblJam;
    private System.Windows.Forms.Panel pnlIsi;
    private System.Windows.Forms.PictureBox picLogoUnsia;
    private System.Windows.Forms.PictureBox picLogo;
    private System.Windows.Forms.Label lblVersi;
    private System.Windows.Forms.Label lblTagline;
    private System.Windows.Forms.Label lblSub;
    private System.Windows.Forms.GroupBox grpIdentitas;
    private System.Windows.Forms.Label lblKey1;
    private System.Windows.Forms.Label lblVal1;
    private System.Windows.Forms.Label lblKey2;
    private System.Windows.Forms.Label lblVal2;
    private System.Windows.Forms.Label lblKey3;
    private System.Windows.Forms.Label lblVal3;
    private System.Windows.Forms.Label lblKey4;
    private System.Windows.Forms.Label lblVal4;
    private System.Windows.Forms.Label lblKey5;
    private System.Windows.Forms.Label lblVal5;
    private System.Windows.Forms.GroupBox grpKelompok;
    private System.Windows.Forms.DataGridView dgvAnggota;
    private System.Windows.Forms.DataGridViewTextBoxColumn colNama;
    private System.Windows.Forms.DataGridViewTextBoxColumn colNim;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPeran;
    private System.Windows.Forms.Label lblCopyright;
    private System.Windows.Forms.Panel pnlTombol;
    private System.Windows.Forms.Button btnTutup;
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
        this.picLogoHeader = new System.Windows.Forms.PictureBox();
        this.lblInstitusi = new System.Windows.Forms.Label();
        this.lblJudul = new System.Windows.Forms.Label();
        this.lblJam = new System.Windows.Forms.Label();
        this.pnlIsi = new System.Windows.Forms.Panel();
        this.picLogoUnsia = new System.Windows.Forms.PictureBox();
        this.picLogo = new System.Windows.Forms.PictureBox();
        this.lblVersi = new System.Windows.Forms.Label();
        this.lblTagline = new System.Windows.Forms.Label();
        this.lblSub = new System.Windows.Forms.Label();
        this.grpIdentitas = new System.Windows.Forms.GroupBox();
        this.lblKey1 = new System.Windows.Forms.Label();
        this.lblVal1 = new System.Windows.Forms.Label();
        this.lblKey2 = new System.Windows.Forms.Label();
        this.lblVal2 = new System.Windows.Forms.Label();
        this.lblKey3 = new System.Windows.Forms.Label();
        this.lblVal3 = new System.Windows.Forms.Label();
        this.lblKey4 = new System.Windows.Forms.Label();
        this.lblVal4 = new System.Windows.Forms.Label();
        this.lblKey5 = new System.Windows.Forms.Label();
        this.lblVal5 = new System.Windows.Forms.Label();
        this.grpKelompok = new System.Windows.Forms.GroupBox();
        this.dgvAnggota = new System.Windows.Forms.DataGridView();
        this.colNama = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colNim = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colPeran = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.lblCopyright = new System.Windows.Forms.Label();
        this.pnlTombol = new System.Windows.Forms.Panel();
        this.btnTutup = new System.Windows.Forms.Button();
        this.lblFooter = new System.Windows.Forms.Label();
        this.tmrJam = new System.Windows.Forms.Timer(this.components);
        this.pnlHeader.SuspendLayout();
        this.pnlIsi.SuspendLayout();
        this.grpIdentitas.SuspendLayout();
        this.grpKelompok.SuspendLayout();
        this.pnlTombol.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.picLogoHeader)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.picLogoUnsia)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvAnggota)).BeginInit();
        this.SuspendLayout();
        //
        // pnlHeader
        //
        this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
        this.pnlHeader.Controls.Add(this.picLogoHeader);
        this.pnlHeader.Controls.Add(this.lblInstitusi);
        this.pnlHeader.Controls.Add(this.lblJudul);
        this.pnlHeader.Controls.Add(this.lblJam);
        this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlHeader.Name = "pnlHeader";
        this.pnlHeader.Size = new System.Drawing.Size(620, 52);
        //
        // picLogoHeader
        //
        this.picLogoHeader.Location = new System.Drawing.Point(8, 6);
        this.picLogoHeader.Name = "picLogoHeader";
        this.picLogoHeader.Size = new System.Drawing.Size(40, 40);
        this.picLogoHeader.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.picLogoHeader.TabStop = false;
        //
        // lblInstitusi
        //
        this.lblInstitusi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblInstitusi.ForeColor = System.Drawing.Color.White;
        this.lblInstitusi.Location = new System.Drawing.Point(56, 7);
        this.lblInstitusi.Name = "lblInstitusi";
        this.lblInstitusi.Size = new System.Drawing.Size(280, 18);
        this.lblInstitusi.Text = "UNIVERSITAS SIBER ASIA";
        //
        // lblJudul
        //
        this.lblJudul.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
        this.lblJudul.ForeColor = System.Drawing.Color.White;
        this.lblJudul.Location = new System.Drawing.Point(56, 25);
        this.lblJudul.Name = "lblJudul";
        this.lblJudul.Size = new System.Drawing.Size(280, 22);
        this.lblJudul.Text = "Tentang Aplikasi";
        //
        // lblJam
        //
        this.lblJam.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblJam.ForeColor = System.Drawing.Color.White;
        this.lblJam.Location = new System.Drawing.Point(436, 16);
        this.lblJam.Name = "lblJam";
        this.lblJam.Size = new System.Drawing.Size(172, 20);
        this.lblJam.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // picLogoUnsia
        //
        this.picLogoUnsia.Location = new System.Drawing.Point(16, 8);
        this.picLogoUnsia.Name = "picLogoUnsia";
        this.picLogoUnsia.Size = new System.Drawing.Size(110, 92);
        this.picLogoUnsia.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.picLogoUnsia.TabStop = false;
        //
        // picLogo
        //
        this.picLogo.Location = new System.Drawing.Point(494, 8);
        this.picLogo.Name = "picLogo";
        this.picLogo.Size = new System.Drawing.Size(110, 92);
        this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.picLogo.TabStop = false;
        //
        // lblVersi
        //
        this.lblVersi.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
        this.lblVersi.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
        this.lblVersi.Location = new System.Drawing.Point(126, 10);
        this.lblVersi.Name = "lblVersi";
        this.lblVersi.Size = new System.Drawing.Size(368, 36);
        this.lblVersi.Text = "SpecPOS v1.0.0";
        this.lblVersi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        //
        // lblTagline
        //
        this.lblTagline.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic);
        this.lblTagline.ForeColor = System.Drawing.Color.FromArgb(33, 33, 33);
        this.lblTagline.Location = new System.Drawing.Point(126, 48);
        this.lblTagline.Name = "lblTagline";
        this.lblTagline.Size = new System.Drawing.Size(368, 20);
        this.lblTagline.Text = "Point of Sale Spesialis Komputer & Spesifikasi";
        this.lblTagline.UseMnemonic = false;
        this.lblTagline.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        //
        // lblSub
        //
        this.lblSub.Font = new System.Drawing.Font("Segoe UI", 9.75F);
        this.lblSub.ForeColor = System.Drawing.Color.FromArgb(97, 97, 97);
        this.lblSub.Location = new System.Drawing.Point(126, 70);
        this.lblSub.Name = "lblSub";
        this.lblSub.Size = new System.Drawing.Size(368, 20);
        this.lblSub.Text = "UTS Pemrograman Visual — Kelompok 8";
        this.lblSub.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        //
        // grpIdentitas
        //
        this.grpIdentitas.Controls.Add(this.lblKey1);
        this.grpIdentitas.Controls.Add(this.lblVal1);
        this.grpIdentitas.Controls.Add(this.lblKey2);
        this.grpIdentitas.Controls.Add(this.lblVal2);
        this.grpIdentitas.Controls.Add(this.lblKey3);
        this.grpIdentitas.Controls.Add(this.lblVal3);
        this.grpIdentitas.Controls.Add(this.lblKey4);
        this.grpIdentitas.Controls.Add(this.lblVal4);
        this.grpIdentitas.Controls.Add(this.lblKey5);
        this.grpIdentitas.Controls.Add(this.lblVal5);
        this.grpIdentitas.Location = new System.Drawing.Point(16, 110);
        this.grpIdentitas.Name = "grpIdentitas";
        this.grpIdentitas.Size = new System.Drawing.Size(588, 170);
        this.grpIdentitas.TabIndex = 3;
        this.grpIdentitas.TabStop = false;
        this.grpIdentitas.Text = "Identitas Tugas";
        //
        // lblKey1
        //
        this.lblKey1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
        this.lblKey1.Location = new System.Drawing.Point(16, 26);
        this.lblKey1.Name = "lblKey1";
        this.lblKey1.Size = new System.Drawing.Size(150, 20);
        this.lblKey1.Text = "Institusi";
        //
        // lblVal1
        //
        this.lblVal1.Location = new System.Drawing.Point(172, 26);
        this.lblVal1.Name = "lblVal1";
        this.lblVal1.Size = new System.Drawing.Size(400, 20);
        this.lblVal1.Text = "UNIVERSITAS SIBER ASIA (UNSIA)";
        //
        // lblKey2
        //
        this.lblKey2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
        this.lblKey2.Location = new System.Drawing.Point(16, 54);
        this.lblKey2.Name = "lblKey2";
        this.lblKey2.Size = new System.Drawing.Size(150, 20);
        this.lblKey2.Text = "Mata Kuliah";
        //
        // lblVal2
        //
        this.lblVal2.Location = new System.Drawing.Point(172, 54);
        this.lblVal2.Name = "lblVal2";
        this.lblVal2.Size = new System.Drawing.Size(400, 20);
        this.lblVal2.Text = "Pemrograman Visual";
        //
        // lblKey3
        //
        this.lblKey3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
        this.lblKey3.Location = new System.Drawing.Point(16, 82);
        this.lblKey3.Name = "lblKey3";
        this.lblKey3.Size = new System.Drawing.Size(150, 20);
        this.lblKey3.Text = "Kelas";
        //
        // lblVal3
        //
        this.lblVal3.Location = new System.Drawing.Point(172, 82);
        this.lblVal3.Name = "lblVal3";
        this.lblVal3.Size = new System.Drawing.Size(400, 20);
        this.lblVal3.Text = "IF103";
        //
        // lblKey4
        //
        this.lblKey4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
        this.lblKey4.Location = new System.Drawing.Point(16, 110);
        this.lblKey4.Name = "lblKey4";
        this.lblKey4.Size = new System.Drawing.Size(150, 20);
        this.lblKey4.Text = "Program Studi";
        //
        // lblVal4
        //
        this.lblVal4.Location = new System.Drawing.Point(172, 110);
        this.lblVal4.Name = "lblVal4";
        this.lblVal4.Size = new System.Drawing.Size(400, 20);
        this.lblVal4.Text = "PJJ Informatika S1";
        //
        // lblKey5
        //
        this.lblKey5.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
        this.lblKey5.Location = new System.Drawing.Point(16, 138);
        this.lblKey5.Name = "lblKey5";
        this.lblKey5.Size = new System.Drawing.Size(150, 20);
        this.lblKey5.Text = "Dosen";
        //
        // lblVal5
        //
        this.lblVal5.Location = new System.Drawing.Point(172, 138);
        this.lblVal5.Name = "lblVal5";
        this.lblVal5.Size = new System.Drawing.Size(400, 24);
        this.lblVal5.Text = "Ir. Ahmad Chusyairi, M.Kom., CDS., IPM., ASEAN Eng";
        //
        // grpKelompok
        //
        this.grpKelompok.Controls.Add(this.dgvAnggota);
        this.grpKelompok.Location = new System.Drawing.Point(16, 288);
        this.grpKelompok.Name = "grpKelompok";
        this.grpKelompok.Size = new System.Drawing.Size(588, 190);
        this.grpKelompok.TabIndex = 4;
        this.grpKelompok.TabStop = false;
        this.grpKelompok.Text = "Kelompok 8";
        //
        // dgvAnggota
        //
        this.dgvAnggota.AllowUserToAddRows = false;
        this.dgvAnggota.AllowUserToDeleteRows = false;
        this.dgvAnggota.AllowUserToResizeRows = false;
        this.dgvAnggota.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvAnggota.BackgroundColor = System.Drawing.Color.White;
        this.dgvAnggota.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvAnggota.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNama, this.colNim, this.colPeran});
        this.dgvAnggota.Location = new System.Drawing.Point(12, 24);
        this.dgvAnggota.Name = "dgvAnggota";
        this.dgvAnggota.ReadOnly = true;
        this.dgvAnggota.RowHeadersVisible = false;
        this.dgvAnggota.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvAnggota.Size = new System.Drawing.Size(564, 154);
        this.dgvAnggota.TabIndex = 0;
        //
        // colNama
        //
        this.colNama.HeaderText = "Nama";
        this.colNama.Name = "colNama";
        this.colNama.ReadOnly = true;
        //
        // colNim
        //
        this.colNim.HeaderText = "NIM";
        this.colNim.Name = "colNim";
        this.colNim.ReadOnly = true;
        //
        // colPeran
        //
        this.colPeran.HeaderText = "Peran";
        this.colPeran.Name = "colPeran";
        this.colPeran.ReadOnly = true;
        //
        // lblCopyright
        //
        this.lblCopyright.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
        this.lblCopyright.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
        this.lblCopyright.Location = new System.Drawing.Point(16, 486);
        this.lblCopyright.Name = "lblCopyright";
        this.lblCopyright.Size = new System.Drawing.Size(588, 24);
        this.lblCopyright.Text = "© 2026 Kelompok 8 — UTS Pemrograman Visual";
        this.lblCopyright.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        //
        // pnlIsi
        //
        this.pnlIsi.Controls.Add(this.picLogoUnsia);
        this.pnlIsi.Controls.Add(this.picLogo);
        this.pnlIsi.Controls.Add(this.lblVersi);
        this.pnlIsi.Controls.Add(this.lblTagline);
        this.pnlIsi.Controls.Add(this.lblSub);
        this.pnlIsi.Controls.Add(this.grpIdentitas);
        this.pnlIsi.Controls.Add(this.grpKelompok);
        this.pnlIsi.Controls.Add(this.lblCopyright);
        this.pnlIsi.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlIsi.Name = "pnlIsi";
        this.pnlIsi.Size = new System.Drawing.Size(620, 534);
        //
        // btnTutup
        //
        this.btnTutup.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
        this.btnTutup.ForeColor = System.Drawing.Color.White;
        this.btnTutup.Location = new System.Drawing.Point(524, 8);
        this.btnTutup.Name = "btnTutup";
        this.btnTutup.Size = new System.Drawing.Size(84, 30);
        this.btnTutup.Text = "Tutup";
        this.btnTutup.UseVisualStyleBackColor = false;
        this.btnTutup.Click += new System.EventHandler(this.btnTutup_Click);
        //
        // pnlTombol
        //
        this.pnlTombol.Controls.Add(this.btnTutup);
        this.pnlTombol.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.pnlTombol.Name = "pnlTombol";
        this.pnlTombol.Size = new System.Drawing.Size(620, 46);
        //
        // lblFooter
        //
        this.lblFooter.BackColor = System.Drawing.Color.FromArgb(224, 224, 224);
        this.lblFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(97, 97, 97);
        this.lblFooter.Name = "lblFooter";
        this.lblFooter.Size = new System.Drawing.Size(620, 24);
        this.lblFooter.Text = "Footer";
        //
        // tmrJam
        //
        this.tmrJam.Interval = 1000;
        this.tmrJam.Tick += new System.EventHandler(this.tmrJam_Tick);
        //
        // FormAbout
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
        this.ClientSize = new System.Drawing.Size(620, 656);
        this.Controls.Add(this.pnlIsi);
        this.Controls.Add(this.pnlTombol);
        this.Controls.Add(this.lblFooter);
        this.Controls.Add(this.pnlHeader);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "FormAbout";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Tentang SpecPOS";
        this.Load += new System.EventHandler(this.FormAbout_Load);
        this.pnlHeader.ResumeLayout(false);
        this.pnlIsi.ResumeLayout(false);
        this.grpIdentitas.ResumeLayout(false);
        this.grpKelompok.ResumeLayout(false);
        this.pnlTombol.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.picLogoHeader)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.picLogoUnsia)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvAnggota)).EndInit();
        this.ResumeLayout(false);
    }
}
