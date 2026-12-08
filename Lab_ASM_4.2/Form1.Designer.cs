namespace Lab_ASM_4._2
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
            fileToolStripMenuItem = new ToolStripMenuItem();
            taoMơiToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            mơFileToolStripMenuItem = new ToolStripMenuItem();
            lưuFileToolStripMenuItem = new ToolStripMenuItem();
            thoatToolStripMenuItem = new ToolStripMenuItem();
            biênDichVaThưcThiToolStripMenuItem = new ToolStripMenuItem();
            biênDichToolStripMenuItem = new ToolStripMenuItem();
            thưcThiToolStripMenuItem = new ToolStripMenuItem();
            toolStrip1 = new ToolStrip();
            tsbBienDich = new ToolStripButton();
            tsbThucThi = new ToolStripButton();
            statusStrip1 = new StatusStrip();
            tsslTrangThai = new ToolStripStatusLabel();
            pnlLineNumbers = new Panel();
            richTextBox1 = new RichTextBox();
            openFileDialog1 = new OpenFileDialog();
            saveFileDialog1 = new SaveFileDialog();
            menuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, biênDichVaThưcThiToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(5, 2, 0, 2);
            menuStrip1.Size = new Size(820, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { taoMơiToolStripMenuItem, toolStripSeparator1, mơFileToolStripMenuItem, lưuFileToolStripMenuItem, thoatToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "File";
            // 
            // taoMơiToolStripMenuItem
            // 
            taoMơiToolStripMenuItem.Image = Properties.Resources.Screenshot_2026_12_06_165907;
            taoMơiToolStripMenuItem.Name = "taoMơiToolStripMenuItem";
            taoMơiToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.N;
            taoMơiToolStripMenuItem.Size = new Size(184, 26);
            taoMơiToolStripMenuItem.Text = "Tạo mới";
            taoMơiToolStripMenuItem.Click += taoMơiToolStripMenuItem_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(181, 6);
            // 
            // mơFileToolStripMenuItem
            // 
            mơFileToolStripMenuItem.Image = Properties.Resources.Screenshot_2026_12_06_165533;
            mơFileToolStripMenuItem.Name = "mơFileToolStripMenuItem";
            mơFileToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.O;
            mơFileToolStripMenuItem.Size = new Size(184, 26);
            mơFileToolStripMenuItem.Text = "Mở File";
            mơFileToolStripMenuItem.Click += mơFileToolStripMenuItem_Click;
            // 
            // lưuFileToolStripMenuItem
            // 
            lưuFileToolStripMenuItem.Image = Properties.Resources.Screenshot_2026_12_06_165606;
            lưuFileToolStripMenuItem.Name = "lưuFileToolStripMenuItem";
            lưuFileToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.S;
            lưuFileToolStripMenuItem.Size = new Size(184, 26);
            lưuFileToolStripMenuItem.Text = "Lưu File";
            lưuFileToolStripMenuItem.Click += lưuFileToolStripMenuItem_Click;
            // 
            // thoatToolStripMenuItem
            // 
            thoatToolStripMenuItem.Name = "thoatToolStripMenuItem";
            thoatToolStripMenuItem.ShortcutKeys = Keys.Alt | Keys.F4;
            thoatToolStripMenuItem.Size = new Size(184, 26);
            thoatToolStripMenuItem.Text = "Thoát";
            thoatToolStripMenuItem.Click += thoatToolStripMenuItem_Click;
            // 
            // biênDichVaThưcThiToolStripMenuItem
            // 
            biênDichVaThưcThiToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { biênDichToolStripMenuItem, thưcThiToolStripMenuItem });
            biênDichVaThưcThiToolStripMenuItem.Name = "biênDichVaThưcThiToolStripMenuItem";
            biênDichVaThưcThiToolStripMenuItem.Size = new Size(127, 20);
            biênDichVaThưcThiToolStripMenuItem.Text = "Biên dịch và thực thi";
            // 
            // biênDichToolStripMenuItem
            // 
            biênDichToolStripMenuItem.Image = Properties.Resources.Screenshot_2026_12_06_165635;
            biênDichToolStripMenuItem.Name = "biênDichToolStripMenuItem";
            biênDichToolStripMenuItem.ShortcutKeys = Keys.F6;
            biênDichToolStripMenuItem.Size = new Size(184, 26);
            biênDichToolStripMenuItem.Text = "Biên dịch";
            biênDichToolStripMenuItem.Click += biênDichToolStripMenuItem_Click;
            // 
            // thưcThiToolStripMenuItem
            // 
            thưcThiToolStripMenuItem.Image = Properties.Resources.Screenshot_2026_12_06_165652;
            thưcThiToolStripMenuItem.Name = "thưcThiToolStripMenuItem";
            thưcThiToolStripMenuItem.ShortcutKeys = Keys.F5;
            thưcThiToolStripMenuItem.Size = new Size(184, 26);
            thưcThiToolStripMenuItem.Text = "Thực thi";
            thưcThiToolStripMenuItem.Click += thưcThiToolStripMenuItem_Click;
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { tsbBienDich, tsbThucThi });
            toolStrip1.Location = new Point(0, 24);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(820, 27);
            toolStrip1.TabIndex = 2;
            toolStrip1.Text = "toolStrip1";
            // 
            // tsbBienDich
            // 
            tsbBienDich.Image = Properties.Resources.Screenshot_2026_12_06_165635;
            tsbBienDich.ImageTransparentColor = Color.Magenta;
            tsbBienDich.Name = "tsbBienDich";
            tsbBienDich.Size = new Size(80, 24);
            tsbBienDich.Text = "Biên dịch";
            tsbBienDich.Click += biênDichToolStripMenuItem_Click;
            // 
            // tsbThucThi
            // 
            tsbThucThi.Image = Properties.Resources.Screenshot_2026_12_06_165652;
            tsbThucThi.ImageTransparentColor = Color.Magenta;
            tsbThucThi.Name = "tsbThucThi";
            tsbThucThi.Size = new Size(78, 24);
            tsbThucThi.Text = "Thực Thi";
            tsbThucThi.Click += thưcThiToolStripMenuItem_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { tsslTrangThai });
            statusStrip1.Location = new Point(0, 448);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(820, 23);
            statusStrip1.TabIndex = 3;
            statusStrip1.Text = "statusStrip1";
            // 
            // tsslTrangThai
            // 
            tsslTrangThai.Font = new Font("Cascadia Mono", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tsslTrangThai.Name = "tsslTrangThai";
            tsslTrangThai.Size = new Size(805, 18);
            tsslTrangThai.Spring = true;
            tsslTrangThai.Text = "Ready";
            tsslTrangThai.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlLineNumbers
            // 
            pnlLineNumbers.BackColor = Color.FromArgb(240, 240, 240);
            pnlLineNumbers.BorderStyle = BorderStyle.FixedSingle;
            pnlLineNumbers.Dock = DockStyle.Left;
            pnlLineNumbers.Location = new Point(0, 51);
            pnlLineNumbers.Name = "pnlLineNumbers";
            pnlLineNumbers.Size = new Size(46, 397);
            pnlLineNumbers.TabIndex = 4;
            pnlLineNumbers.Paint += pnlLineNumbers_Paint;
            // 
            // richTextBox1
            // 
            richTextBox1.AcceptsTab = true;
            richTextBox1.BorderStyle = BorderStyle.FixedSingle;
            richTextBox1.Dock = DockStyle.Fill;
            richTextBox1.Font = new Font("Cascadia Mono", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            richTextBox1.Location = new Point(46, 51);
            richTextBox1.Margin = new Padding(3, 2, 3, 2);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(774, 397);
            richTextBox1.TabIndex = 1;
            richTextBox1.Text = "";
            richTextBox1.WordWrap = false;
            richTextBox1.VScroll += richTextBox1_VScroll;
            richTextBox1.TextChanged += richTextBox1_TextChanged;
            richTextBox1.Resize += richTextBox1_Resize;
            // 
            // openFileDialog1
            // 
            openFileDialog1.Filter = "CPP Files (*.cpp)|*.cpp";
            // 
            // saveFileDialog1
            // 
            saveFileDialog1.DefaultExt = "cpp";
            saveFileDialog1.Filter = "CPP Files (*.cpp)|*.cpp";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(820, 471);
            Controls.Add(richTextBox1);
            Controls.Add(pnlLineNumbers);
            Controls.Add(statusStrip1);
            Controls.Add(toolStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bài tập LT Windows";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem taoMơiToolStripMenuItem;
        private ToolStripMenuItem mơFileToolStripMenuItem;
        private ToolStripMenuItem lưuFileToolStripMenuItem;
        private ToolStripMenuItem thoatToolStripMenuItem;
        private ToolStripMenuItem biênDichVaThưcThiToolStripMenuItem;
        private ToolStripMenuItem biênDichToolStripMenuItem;
        private ToolStripMenuItem thưcThiToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStrip toolStrip1;
        private ToolStripButton tsbBienDich;
        private ToolStripButton tsbThucThi;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel tsslTrangThai;
        private Panel pnlLineNumbers;
        private RichTextBox richTextBox1;
        private OpenFileDialog openFileDialog1;
        private SaveFileDialog saveFileDialog1;
    }
}