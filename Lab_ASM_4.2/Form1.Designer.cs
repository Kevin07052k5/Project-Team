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
            mơFileToolStripMenuItem = new ToolStripMenuItem();
            lưuFileToolStripMenuItem = new ToolStripMenuItem();
            thoatToolStripMenuItem = new ToolStripMenuItem();
            biênDichVaThưcThiToolStripMenuItem = new ToolStripMenuItem();
            biênDichToolStripMenuItem = new ToolStripMenuItem();
            thưcThiToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            richTextBox1 = new RichTextBox();
            openFileDialog1 = new OpenFileDialog();
            saveFileDialog1 = new SaveFileDialog();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, biênDichVaThưcThiToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { taoMơiToolStripMenuItem, toolStripSeparator1, mơFileToolStripMenuItem, lưuFileToolStripMenuItem, thoatToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(46, 24);
            fileToolStripMenuItem.Text = "File";
            // 
            // taoMơiToolStripMenuItem
            // 
            taoMơiToolStripMenuItem.Image = Properties.Resources.Screenshot_2026_12_06_165907;
            taoMơiToolStripMenuItem.Name = "taoMơiToolStripMenuItem";
            taoMơiToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.N;
            taoMơiToolStripMenuItem.Size = new Size(224, 26);
            taoMơiToolStripMenuItem.Text = "Tạo mới";
            // 
            // mơFileToolStripMenuItem
            // 
            mơFileToolStripMenuItem.Image = Properties.Resources.Screenshot_2026_12_06_165533;
            mơFileToolStripMenuItem.Name = "mơFileToolStripMenuItem";
            mơFileToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.O;
            mơFileToolStripMenuItem.Size = new Size(224, 26);
            mơFileToolStripMenuItem.Text = "Mở File";
            // 
            // lưuFileToolStripMenuItem
            // 
            lưuFileToolStripMenuItem.Image = Properties.Resources.Screenshot_2026_12_06_165606;
            lưuFileToolStripMenuItem.Name = "lưuFileToolStripMenuItem";
            lưuFileToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.S;
            lưuFileToolStripMenuItem.Size = new Size(224, 26);
            lưuFileToolStripMenuItem.Text = "Lưu File";
            // 
            // thoatToolStripMenuItem
            // 
            thoatToolStripMenuItem.Name = "thoatToolStripMenuItem";
            thoatToolStripMenuItem.ShortcutKeys = Keys.Alt | Keys.F4;
            thoatToolStripMenuItem.Size = new Size(224, 26);
            thoatToolStripMenuItem.Text = "Thoát";
            // 
            // biênDichVaThưcThiToolStripMenuItem
            // 
            biênDichVaThưcThiToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { biênDichToolStripMenuItem, thưcThiToolStripMenuItem });
            biênDichVaThưcThiToolStripMenuItem.Name = "biênDichVaThưcThiToolStripMenuItem";
            biênDichVaThưcThiToolStripMenuItem.Size = new Size(157, 24);
            biênDichVaThưcThiToolStripMenuItem.Text = "Biên dịch và thực thi";
            // 
            // biênDichToolStripMenuItem
            // 
            biênDichToolStripMenuItem.Image = Properties.Resources.Screenshot_2026_12_06_165635;
            biênDichToolStripMenuItem.Name = "biênDichToolStripMenuItem";
            biênDichToolStripMenuItem.ShortcutKeys = Keys.F6;
            biênDichToolStripMenuItem.Size = new Size(224, 26);
            biênDichToolStripMenuItem.Text = "Biên dịch";
            // 
            // thưcThiToolStripMenuItem
            // 
            thưcThiToolStripMenuItem.Image = Properties.Resources.Screenshot_2026_12_06_165652;
            thưcThiToolStripMenuItem.Name = "thưcThiToolStripMenuItem";
            thưcThiToolStripMenuItem.ShortcutKeys = Keys.F5;
            thưcThiToolStripMenuItem.Size = new Size(224, 26);
            thưcThiToolStripMenuItem.Text = "Thực thi";
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(221, 6);
            // 
            // richTextBox1
            // 
            richTextBox1.Dock = DockStyle.Fill;
            richTextBox1.Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            richTextBox1.Location = new Point(0, 28);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(800, 422);
            richTextBox1.TabIndex = 1;
            richTextBox1.Text = "";
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(richTextBox1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Bài tập LT Windows";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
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
        private RichTextBox richTextBox1;
        private OpenFileDialog openFileDialog1;
        private SaveFileDialog saveFileDialog1;
    }
}
