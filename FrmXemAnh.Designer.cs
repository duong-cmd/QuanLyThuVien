partial class FrmXemAnh
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.picAnh = new System.Windows.Forms.PictureBox();
        ((System.ComponentModel.ISupportInitialize)(this.picAnh)).BeginInit();
        this.SuspendLayout();
        this.picAnh.Dock = System.Windows.Forms.DockStyle.Fill;
        this.picAnh.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.picAnh.Size = new System.Drawing.Size(520, 720);
        this.picAnh.TabStop = false;
        this.picAnh.Name = "picAnh";
        this.picAnh.TabIndex = 0;
        this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        this.BackColor = System.Drawing.Color.White;
        this.ClientSize = new System.Drawing.Size(520, 720);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Ảnh bìa sách";
        this.Controls.Add(this.picAnh);
        this.Name = "FrmXemAnh";
        ((System.ComponentModel.ISupportInitialize)(this.picAnh)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.PictureBox picAnh;
}
