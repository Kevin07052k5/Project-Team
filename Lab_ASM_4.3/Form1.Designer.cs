namespace Lab_ASM_4._3
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            thôngKêToolStripMenuItem = new ToolStripMenuItem();
            mnuBangke = new ToolStripMenuItem();
            lblTieuDe = new Label();
            label1 = new Label();
            cboHinhThuc = new ComboBox();
            label2 = new Label();
            txtMGD = new TextBox();
            label3 = new Label();
            txtSoTien = new TextBox();
            label4 = new Label();
            txtGhiChu = new TextBox();
            btnThem = new Button();
            dgvGiaoDich = new DataGridView();
            colSTT = new DataGridViewTextBoxColumn();
            colMaGD = new DataGridViewTextBoxColumn();
            colSoTien = new DataGridViewTextBoxColumn();
            label5 = new Label();
            txtSoDu = new TextBox();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGiaoDich).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { thôngKêToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(802, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // thôngKêToolStripMenuItem
            // 
            thôngKêToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnuBangke });
            thôngKêToolStripMenuItem.Name = "thôngKêToolStripMenuItem";
            thôngKêToolStripMenuItem.Size = new Size(84, 24);
            thôngKêToolStripMenuItem.Text = "Thống kê";
            // 
            // mnuBangke
            // 
            mnuBangke.Image = Properties.Resources.Screenshot_2026_12_08_120608;
            mnuBangke.Name = "mnuBangke";
            mnuBangke.ShortcutKeys = Keys.F1;
            mnuBangke.Size = new Size(261, 26);
            mnuBangke.Text = "Thống kê các loại tiền";
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Consolas", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDe.ForeColor = Color.Blue;
            lblTieuDe.Location = new Point(168, 28);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(420, 33);
            lblTieuDe.TabIndex = 1;
            lblTieuDe.Text = "Quản lý dòng tiền giao dịch";
            lblTieuDe.TextAlign = ContentAlignment.TopRight;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(12, 85);
            label1.Name = "label1";
            label1.Size = new Size(89, 23);
            label1.TabIndex = 2;
            label1.Text = "Hình thức";
            // 
            // cboHinhThuc
            // 
            cboHinhThuc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboHinhThuc.FormattingEnabled = true;
            cboHinhThuc.Items.AddRange(new object[] { "Nộp tiền", "Rút tiền" });
            cboHinhThuc.Location = new Point(111, 82);
            cboHinhThuc.Name = "cboHinhThuc";
            cboHinhThuc.Size = new Size(212, 28);
            cboHinhThuc.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(24, 134);
            label2.Name = "label2";
            label2.Size = new Size(51, 23);
            label2.TabIndex = 4;
            label2.Text = "MGD";
            // 
            // txtMGD
            // 
            txtMGD.Location = new Point(111, 131);
            txtMGD.Name = "txtMGD";
            txtMGD.Size = new Size(151, 27);
            txtMGD.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(21, 192);
            label3.Name = "label3";
            label3.Size = new Size(71, 23);
            label3.TabIndex = 6;
            label3.Text = "Số tiền:";
            // 
            // txtSoTien
            // 
            txtSoTien.Location = new Point(111, 189);
            txtSoTien.Name = "txtSoTien";
            txtSoTien.Size = new Size(191, 27);
            txtSoTien.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(24, 250);
            label4.Name = "label4";
            label4.Size = new Size(70, 23);
            label4.TabIndex = 8;
            label4.Text = "Ghi chú";
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new Point(111, 241);
            txtGhiChu.Multiline = true;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(253, 133);
            txtGhiChu.TabIndex = 9;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(197, 410);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 10;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            // 
            // dgvGiaoDich
            // 
            dgvGiaoDich.AllowUserToAddRows = false;
            dgvGiaoDich.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGiaoDich.Columns.AddRange(new DataGridViewColumn[] { colSTT, colMaGD, colSoTien });
            dgvGiaoDich.Location = new Point(370, 82);
            dgvGiaoDich.Name = "dgvGiaoDich";
            dgvGiaoDich.ReadOnly = true;
            dgvGiaoDich.RowHeadersWidth = 51;
            dgvGiaoDich.Size = new Size(420, 359);
            dgvGiaoDich.TabIndex = 11;
            // 
            // colSTT
            // 
            colSTT.HeaderText = "STT";
            colSTT.MinimumWidth = 6;
            colSTT.Name = "colSTT";
            colSTT.ReadOnly = true;
            colSTT.Width = 125;
            // 
            // colMaGD
            // 
            colMaGD.HeaderText = "Mã GD";
            colMaGD.MinimumWidth = 6;
            colMaGD.Name = "colMaGD";
            colMaGD.ReadOnly = true;
            colMaGD.Width = 125;
            // 
            // colSoTien
            // 
            colSoTien.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colSoTien.HeaderText = "Số Tiền";
            colSoTien.MinimumWidth = 6;
            colSoTien.Name = "colSoTien";
            colSoTien.ReadOnly = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(489, 455);
            label5.Name = "label5";
            label5.Size = new Size(51, 20);
            label5.TabIndex = 12;
            label5.Text = "Số dư:";
            label5.Click += label5_Click;
            // 
            // txtSoDu
            // 
            txtSoDu.Font = new Font("Consolas", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtSoDu.Location = new Point(546, 452);
            txtSoDu.Name = "txtSoDu";
            txtSoDu.ReadOnly = true;
            txtSoDu.Size = new Size(244, 29);
            txtSoDu.TabIndex = 13;
            txtSoDu.Text = "0";
            txtSoDu.TextAlign = HorizontalAlignment.Right;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(802, 482);
            Controls.Add(txtSoDu);
            Controls.Add(label5);
            Controls.Add(dgvGiaoDich);
            Controls.Add(btnThem);
            Controls.Add(txtGhiChu);
            Controls.Add(label4);
            Controls.Add(txtSoTien);
            Controls.Add(label3);
            Controls.Add(txtMGD);
            Controls.Add(label2);
            Controls.Add(cboHinhThuc);
            Controls.Add(label1);
            Controls.Add(lblTieuDe);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý dòng tiền";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGiaoDich).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem thôngKêToolStripMenuItem;
        private ToolStripMenuItem mnuBangke;
        private Label lblTieuDe;
        private Label label1;
        private ComboBox cboHinhThuc;
        private Label label2;
        private TextBox txtMGD;
        private Label label3;
        private TextBox txtSoTien;
        private Label label4;
        private TextBox txtGhiChu;
        private Button btnThem;
        private DataGridView dgvGiaoDich;
        private DataGridViewTextBoxColumn colSTT;
        private DataGridViewTextBoxColumn colMaGD;
        private DataGridViewTextBoxColumn colSoTien;
        private Label label5;
        private TextBox txtSoDu;
    }
}
