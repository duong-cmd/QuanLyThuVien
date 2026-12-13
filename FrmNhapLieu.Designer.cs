partial class FrmNhapLieu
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
        this.flowFields = new System.Windows.Forms.FlowLayoutPanel();
        this.flowBottom = new System.Windows.Forms.FlowLayoutPanel();
        this.btnHuy = new System.Windows.Forms.Button();
        this.btnLuu = new System.Windows.Forms.Button();
        this.flowFields.SuspendLayout();
        this.flowBottom.SuspendLayout();
        this.SuspendLayout();
        this.flowFields.Dock = System.Windows.Forms.DockStyle.Fill;
        this.flowFields.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
        this.flowFields.WrapContents = false;
        this.flowFields.AutoScroll = true;
        this.flowFields.Padding = new System.Windows.Forms.Padding(20, 14, 20, 0);
        this.flowFields.Size = new System.Drawing.Size(420, 242);
        this.flowFields.Name = "flowFields";
        this.flowFields.TabIndex = 0;
        this.flowBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.flowBottom.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        this.flowBottom.Padding = new System.Windows.Forms.Padding(16, 8, 16, 0);
        this.flowBottom.Size = new System.Drawing.Size(420, 58);
        this.flowBottom.Name = "flowBottom";
        this.flowBottom.TabIndex = 1;
        this.flowBottom.Controls.Add(this.btnHuy);
        this.flowBottom.Controls.Add(this.btnLuu);
        this.btnHuy.AutoSize = true;
        this.btnHuy.BackColor = System.Drawing.Color.FromArgb(107, 114, 128);
        this.btnHuy.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnHuy.FlatAppearance.BorderSize = 0;
        this.btnHuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnHuy.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnHuy.ForeColor = System.Drawing.Color.White;
        this.btnHuy.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
        this.btnHuy.Size = new System.Drawing.Size(80, 36);
        this.btnHuy.Text = "Hủy";
        this.btnHuy.UseVisualStyleBackColor = false;
        this.btnHuy.UseMnemonic = false;
        this.btnHuy.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnHuy.Name = "btnHuy";
        this.btnHuy.TabIndex = 2;
        this.btnLuu.AutoSize = true;
        this.btnLuu.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
        this.btnLuu.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnLuu.FlatAppearance.BorderSize = 0;
        this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnLuu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnLuu.ForeColor = System.Drawing.Color.White;
        this.btnLuu.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
        this.btnLuu.Size = new System.Drawing.Size(80, 36);
        this.btnLuu.Text = "Lưu";
        this.btnLuu.UseVisualStyleBackColor = false;
        this.btnLuu.UseMnemonic = false;
        this.btnLuu.Name = "btnLuu";
        this.btnLuu.TabIndex = 3;
        this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
        this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        this.BackColor = System.Drawing.Color.White;
        this.ClientSize = new System.Drawing.Size(420, 300);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Nhập liệu";
        this.AcceptButton = this.btnLuu;
        this.CancelButton = this.btnHuy;
        this.Controls.Add(this.flowFields);
        this.Controls.Add(this.flowBottom);
        this.Name = "FrmNhapLieu";
        this.flowFields.ResumeLayout(false);
        this.flowFields.PerformLayout();
        this.flowBottom.ResumeLayout(false);
        this.flowBottom.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.FlowLayoutPanel flowFields;
    private System.Windows.Forms.FlowLayoutPanel flowBottom;
    private System.Windows.Forms.Button btnHuy;
    private System.Windows.Forms.Button btnLuu;
}
