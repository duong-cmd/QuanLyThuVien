partial class FrmDoiMatKhau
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
        this.lblCu = new System.Windows.Forms.Label();
        this.txtCu = new System.Windows.Forms.TextBox();
        this.lblMoi = new System.Windows.Forms.Label();
        this.txtMoi = new System.Windows.Forms.TextBox();
        this.lblNhapLai = new System.Windows.Forms.Label();
        this.txtNhapLai = new System.Windows.Forms.TextBox();
        this.btnLuu = new System.Windows.Forms.Button();
        this.btnHuy = new System.Windows.Forms.Button();
        this.SuspendLayout();
        this.lblCu.AutoSize = true;
        this.lblCu.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblCu.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
        this.lblCu.Margin = new System.Windows.Forms.Padding(0, 8, 8, 0);
        this.lblCu.Text = "Mật khẩu hiện tại";
        this.lblCu.UseMnemonic = false;
        this.lblCu.Location = new System.Drawing.Point(24, 18);
        this.lblCu.Name = "lblCu";
        this.lblCu.TabIndex = 0;
        this.txtCu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtCu.Font = new System.Drawing.Font("Segoe UI", 10.5F);
        this.txtCu.Size = new System.Drawing.Size(310, 26);
        this.txtCu.Location = new System.Drawing.Point(24, 38);
        this.txtCu.UseSystemPasswordChar = true;
        this.txtCu.Name = "txtCu";
        this.txtCu.TabIndex = 1;
        this.lblMoi.AutoSize = true;
        this.lblMoi.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblMoi.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
        this.lblMoi.Margin = new System.Windows.Forms.Padding(0, 8, 8, 0);
        this.lblMoi.Text = "Mật khẩu mới (tối thiểu 6 ký tự)";
        this.lblMoi.UseMnemonic = false;
        this.lblMoi.Location = new System.Drawing.Point(24, 90);
        this.lblMoi.Name = "lblMoi";
        this.lblMoi.TabIndex = 2;
        this.txtMoi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtMoi.Font = new System.Drawing.Font("Segoe UI", 10.5F);
        this.txtMoi.Size = new System.Drawing.Size(310, 26);
        this.txtMoi.Location = new System.Drawing.Point(24, 110);
        this.txtMoi.UseSystemPasswordChar = true;
        this.txtMoi.Name = "txtMoi";
        this.txtMoi.TabIndex = 3;
        this.lblNhapLai.AutoSize = true;
        this.lblNhapLai.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblNhapLai.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
        this.lblNhapLai.Margin = new System.Windows.Forms.Padding(0, 8, 8, 0);
        this.lblNhapLai.Text = "Nhập lại mật khẩu mới";
        this.lblNhapLai.UseMnemonic = false;
        this.lblNhapLai.Location = new System.Drawing.Point(24, 162);
        this.lblNhapLai.Name = "lblNhapLai";
        this.lblNhapLai.TabIndex = 4;
        this.txtNhapLai.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtNhapLai.Font = new System.Drawing.Font("Segoe UI", 10.5F);
        this.txtNhapLai.Size = new System.Drawing.Size(310, 26);
        this.txtNhapLai.Location = new System.Drawing.Point(24, 182);
        this.txtNhapLai.UseSystemPasswordChar = true;
        this.txtNhapLai.Name = "txtNhapLai";
        this.txtNhapLai.TabIndex = 5;
        this.btnLuu.AutoSize = false;
        this.btnLuu.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
        this.btnLuu.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnLuu.FlatAppearance.BorderSize = 0;
        this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnLuu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnLuu.ForeColor = System.Drawing.Color.White;
        this.btnLuu.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
        this.btnLuu.Size = new System.Drawing.Size(190, 40);
        this.btnLuu.Text = "Đổi mật khẩu";
        this.btnLuu.UseVisualStyleBackColor = false;
        this.btnLuu.UseMnemonic = false;
        this.btnLuu.Location = new System.Drawing.Point(24, 240);
        this.btnLuu.Name = "btnLuu";
        this.btnLuu.TabIndex = 6;
        this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
        this.btnHuy.AutoSize = false;
        this.btnHuy.BackColor = System.Drawing.Color.FromArgb(107, 114, 128);
        this.btnHuy.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnHuy.FlatAppearance.BorderSize = 0;
        this.btnHuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnHuy.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnHuy.ForeColor = System.Drawing.Color.White;
        this.btnHuy.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
        this.btnHuy.Size = new System.Drawing.Size(108, 40);
        this.btnHuy.Text = "Hủy";
        this.btnHuy.UseVisualStyleBackColor = false;
        this.btnHuy.UseMnemonic = false;
        this.btnHuy.Location = new System.Drawing.Point(226, 240);
        this.btnHuy.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnHuy.Name = "btnHuy";
        this.btnHuy.TabIndex = 7;
        this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        this.BackColor = System.Drawing.Color.White;
        this.ClientSize = new System.Drawing.Size(360, 310);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Đổi mật khẩu";
        this.AcceptButton = this.btnLuu;
        this.CancelButton = this.btnHuy;
        this.Controls.Add(this.lblCu);
        this.Controls.Add(this.txtCu);
        this.Controls.Add(this.lblMoi);
        this.Controls.Add(this.txtMoi);
        this.Controls.Add(this.lblNhapLai);
        this.Controls.Add(this.txtNhapLai);
        this.Controls.Add(this.btnLuu);
        this.Controls.Add(this.btnHuy);
        this.Name = "FrmDoiMatKhau";
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblCu;
    private System.Windows.Forms.TextBox txtCu;
    private System.Windows.Forms.Label lblMoi;
    private System.Windows.Forms.TextBox txtMoi;
    private System.Windows.Forms.Label lblNhapLai;
    private System.Windows.Forms.TextBox txtNhapLai;
    private System.Windows.Forms.Button btnLuu;
    private System.Windows.Forms.Button btnHuy;
}
