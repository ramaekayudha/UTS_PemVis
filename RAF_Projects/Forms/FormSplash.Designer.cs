namespace RAF_Projects.Forms;

partial class FormSplash
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.PictureBox picLogoUnsia;
    private System.Windows.Forms.PictureBox picLogo;
    private System.Windows.Forms.Label lblJudul;
    private System.Windows.Forms.Label lblInstitusi;
    private System.Windows.Forms.Label lblStatus;
    private System.Windows.Forms.Label lblCopyright;
    private System.Windows.Forms.ProgressBar prgLoad;
    private System.Windows.Forms.Timer tmrSplash;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.picLogoUnsia = new System.Windows.Forms.PictureBox();
        this.picLogo = new System.Windows.Forms.PictureBox();
        this.lblJudul = new System.Windows.Forms.Label();
        this.lblInstitusi = new System.Windows.Forms.Label();
        this.lblStatus = new System.Windows.Forms.Label();
        this.lblCopyright = new System.Windows.Forms.Label();
        this.prgLoad = new System.Windows.Forms.ProgressBar();
        this.tmrSplash = new System.Windows.Forms.Timer(this.components);
        ((System.ComponentModel.ISupportInitialize)(this.picLogoUnsia)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
        this.SuspendLayout();
        //
        // picLogoUnsia
        //
        this.picLogoUnsia.Location = new System.Drawing.Point(225, 22);
        this.picLogoUnsia.Name = "picLogoUnsia";
        this.picLogoUnsia.Size = new System.Drawing.Size(170, 150);
        this.picLogoUnsia.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.picLogoUnsia.TabStop = false;
        //
        // lblJudul
        //
        this.lblJudul.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
        this.lblJudul.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
        this.lblJudul.Location = new System.Drawing.Point(0, 178);
        this.lblJudul.Name = "lblJudul";
        this.lblJudul.Size = new System.Drawing.Size(620, 40);
        this.lblJudul.TabIndex = 1;
        this.lblJudul.Text = "RAF Projects v1.0.0";
        this.lblJudul.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        //
        // lblInstitusi
        //
        this.lblInstitusi.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        this.lblInstitusi.ForeColor = System.Drawing.Color.FromArgb(33, 33, 33);
        this.lblInstitusi.Location = new System.Drawing.Point(0, 220);
        this.lblInstitusi.Name = "lblInstitusi";
        this.lblInstitusi.Size = new System.Drawing.Size(620, 24);
        this.lblInstitusi.TabIndex = 2;
        this.lblInstitusi.Text = "UNIVERSITAS SIBER ASIA";
        this.lblInstitusi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        //
        // lblStatus
        //
        this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.75F);
        this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(97, 97, 97);
        this.lblStatus.Location = new System.Drawing.Point(0, 248);
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Size = new System.Drawing.Size(620, 20);
        this.lblStatus.TabIndex = 3;
        this.lblStatus.Text = "Memuat data...";
        this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        //
        // picLogo
        //
        this.picLogo.Location = new System.Drawing.Point(270, 274);
        this.picLogo.Name = "picLogo";
        this.picLogo.Size = new System.Drawing.Size(80, 80);
        this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.picLogo.TabStop = false;
        //
        // prgLoad
        //
        this.prgLoad.Location = new System.Drawing.Point(40, 366);
        this.prgLoad.Name = "prgLoad";
        this.prgLoad.Size = new System.Drawing.Size(540, 14);
        this.prgLoad.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
        this.prgLoad.TabIndex = 4;
        //
        // lblCopyright
        //
        this.lblCopyright.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblCopyright.ForeColor = System.Drawing.Color.FromArgb(117, 117, 117);
        this.lblCopyright.Location = new System.Drawing.Point(0, 392);
        this.lblCopyright.Name = "lblCopyright";
        this.lblCopyright.Size = new System.Drawing.Size(620, 20);
        this.lblCopyright.TabIndex = 5;
        this.lblCopyright.Text = "Point of Sale Spesialis Komputer & Spesifikasi";
        this.lblCopyright.UseMnemonic = false;
        this.lblCopyright.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        //
        // tmrSplash
        //
        this.tmrSplash.Interval = 100;
        this.tmrSplash.Tick += new System.EventHandler(this.tmrSplash_Tick);
        //
        // FormSplash
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.White;
        this.ClientSize = new System.Drawing.Size(620, 420);
        this.Controls.Add(this.picLogoUnsia);
        this.Controls.Add(this.picLogo);
        this.Controls.Add(this.lblJudul);
        this.Controls.Add(this.lblInstitusi);
        this.Controls.Add(this.lblStatus);
        this.Controls.Add(this.lblCopyright);
        this.Controls.Add(this.prgLoad);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "FormSplash";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "RAF Projects — Loading";
        this.Load += new System.EventHandler(this.FormSplash_Load);
        ((System.ComponentModel.ISupportInitialize)(this.picLogoUnsia)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
        this.ResumeLayout(false);
    }
}
