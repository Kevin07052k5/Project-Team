namespace Lab_ASM_4._3
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            label1 = new Label();
            txtTongSoTien = new TextBox();
            dvgBangKe = new DataGridView();
            btnLuu = new Button();
            label2 = new Label();
            txtTongCong = new TextBox();
            colMenhGia = new DataGridViewTextBoxColumn();
            colSoTo = new DataGridViewTextBoxColumn();
            colThanhTien = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dvgBangKe).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Consolas", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Blue;
            lblTitle.Location = new Point(143, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(330, 33);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Bảng kê các loại tiền";
            lblTitle.TextAlign = ContentAlignment.TopRight;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(120, 72);
            label1.Name = "label1";
            label1.Size = new Size(94, 20);
            label1.TabIndex = 1;
            label1.Text = "Tổng số tiền:";
            // 
            // txtTongSoTien
            // 
            txtTongSoTien.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtTongSoTien.Location = new Point(220, 67);
            txtTongSoTien.Name = "txtTongSoTien";
            txtTongSoTien.ReadOnly = true;
            txtTongSoTien.Size = new Size(269, 30);
            txtTongSoTien.TabIndex = 2;
            txtTongSoTien.Text = "0";
            txtTongSoTien.TextAlign = HorizontalAlignment.Right;
            // 
            // dvgBangKe
            // 
            dvgBangKe.AllowUserToAddRows = false;
            dvgBangKe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvgBangKe.Columns.AddRange(new DataGridViewColumn[] { colMenhGia, colSoTo, colThanhTien });
            dvgBangKe.Location = new Point(39, 103);
            dvgBangKe.Name = "dvgBangKe";
            dvgBangKe.RowHeadersWidth = 51;
            dvgBangKe.Size = new Size(578, 372);
            dvgBangKe.TabIndex = 3;
            // 
            // btnLuu
            // 
            btnLuu.Enabled = false;
            btnLuu.Location = new Point(39, 496);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(138, 29);
            btnLuu.TabIndex = 4;
            btnLuu.Text = "Lưu / Cập nhật";
            btnLuu.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(269, 505);
            label2.Name = "label2";
            label2.Size = new Size(83, 20);
            label2.TabIndex = 5;
            label2.Text = "Tổng cộng:";
            // 
            // txtTongCong
            // 
            txtTongCong.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtTongCong.ForeColor = Color.Green;
            txtTongCong.Location = new Point(353, 498);
            txtTongCong.Name = "txtTongCong";
            txtTongCong.ReadOnly = true;
            txtTongCong.Size = new Size(264, 30);
            txtTongCong.TabIndex = 6;
            txtTongCong.Text = "0";
            txtTongCong.TextAlign = HorizontalAlignment.Right;
            // 
            // colMenhGia
            // 
            colMenhGia.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colMenhGia.HeaderText = "Mệnh giá";
            colMenhGia.MinimumWidth = 6;
            colMenhGia.Name = "colMenhGia";
            colMenhGia.ReadOnly = true;
            // 
            // colSoTo
            // 
            colSoTo.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colSoTo.HeaderText = "Số tờ";
            colSoTo.MinimumWidth = 6;
            colSoTo.Name = "colSoTo";
            colSoTo.ReadOnly = true;
            // 
            // colThanhTien
            // 
            colThanhTien.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colThanhTien.HeaderText = "Thành tiền";
            colThanhTien.MinimumWidth = 6;
            colThanhTien.Name = "colThanhTien";
            colThanhTien.ReadOnly = true;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(671, 550);
            Controls.Add(txtTongCong);
            Controls.Add(label2);
            Controls.Add(btnLuu);
            Controls.Add(dvgBangKe);
            Controls.Add(txtTongSoTien);
            Controls.Add(label1);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "Form2";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BangKeCacLoaiTien";
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)dvgBangKe).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label label1;
        private TextBox txtTongSoTien;
        private DataGridView dvgBangKe;
        private DataGridViewTextBoxColumn colMenhGia;
        private DataGridViewTextBoxColumn colSoTo;
        private DataGridViewTextBoxColumn colThanhTien;
        private Button btnLuu;
        private Label label2;
        private TextBox txtTongCong;
    }
}