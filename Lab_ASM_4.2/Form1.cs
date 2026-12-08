using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Lab_ASM_4._2
{
    public partial class Form1 : Form
    {
        // Đổi thành đường dẫn đầy đủ nếu máy chưa cấu hình biến môi trường PATH cho gcc
        // Ví dụ: @"C:\Program Files (x86)\Dev-Cpp\MinGW64\bin\gcc.exe"
        private const string GCC_PATH = "gcc.exe";

        private string? _currentFilePath = null;
        private bool _isHighlighting = false;

        [DllImport("user32.dll")]
        private static extern bool LockWindowUpdate(IntPtr hWndLock);

        public Form1()
        {
            InitializeComponent();
        }

        #region 1. Chức năng File (Tạo mới, Mở, Lưu, Thoát)

        private void taoMơiToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            richTextBox1.Clear();
            _currentFilePath = null;
            this.Text = "Bài tập LT Windows";
            SetStatus("Ready", Color.Black);
            pnlLineNumbers.Invalidate();
        }

        private void mơFileToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            openFileDialog1.Title = "Open";
            openFileDialog1.Filter = "CPP Files (*.cpp)|*.cpp|C Files (*.c)|*.c|All Files (*.*)|*.*";
            openFileDialog1.FileName = "";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _currentFilePath = openFileDialog1.FileName;
                    richTextBox1.Text = File.ReadAllText(_currentFilePath, Encoding.UTF8);
                    this.Text = $"Bài tập LT Windows - {_currentFilePath}";
                    SetStatus("Ready", Color.Black);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi mở file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void lưuFileToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            LuuFile(forceDialog: false);
        }

        private bool LuuFile(bool forceDialog)
        {
            if (forceDialog || string.IsNullOrEmpty(_currentFilePath))
            {
                saveFileDialog1.Title = "Lưu File";
                saveFileDialog1.Filter = "CPP Files (*.cpp)|*.cpp";
                saveFileDialog1.DefaultExt = "cpp";
                saveFileDialog1.FileName = "main.cpp";

                if (saveFileDialog1.ShowDialog() != DialogResult.OK)
                    return false;

                _currentFilePath = saveFileDialog1.FileName;
            }

            try
            {
                File.WriteAllText(_currentFilePath!, richTextBox1.Text, Encoding.UTF8);
                this.Text = $"Bài tập LT Windows - {_currentFilePath}";
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void thoatToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

        #region 2. Đánh số dòng trong Panel & Tô màu cú pháp (Syntax Highlighting)

        private void richTextBox1_TextChanged(object? sender, EventArgs e)
        {
            pnlLineNumbers.Invalidate();

            if (!_isHighlighting)
            {
                ToMauCuPhap();
            }
        }

        private void richTextBox1_VScroll(object? sender, EventArgs e)
        {
            pnlLineNumbers.Invalidate();
        }

        private void richTextBox1_Resize(object? sender, EventArgs e)
        {
            pnlLineNumbers.Invalidate();
        }

        private void pnlLineNumbers_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.Clear(pnlLineNumbers.BackColor);

            int firstIndex = richTextBox1.GetCharIndexFromPosition(new Point(0, 0));
            int firstLine = richTextBox1.GetLineFromCharIndex(firstIndex);

            int lastIndex = richTextBox1.GetCharIndexFromPosition(new Point(0, richTextBox1.ClientSize.Height));
            int lastLine = richTextBox1.GetLineFromCharIndex(lastIndex);

            int totalLines = Math.Max(1, richTextBox1.Lines.Length);
            lastLine = Math.Min(totalLines - 1, lastLine + 1);

            using var brush = new SolidBrush(Color.DimGray);
            using var format = new StringFormat { Alignment = StringAlignment.Far };

            for (int i = firstLine; i <= lastLine; i++)
            {
                int charIndex = richTextBox1.GetFirstCharIndexFromLine(i);
                if (charIndex < 0 && i > 0) continue;

                Point pos = (charIndex >= 0)
                    ? richTextBox1.GetPositionFromCharIndex(charIndex)
                    : new Point(0, 2);

                RectangleF rect = new RectangleF(0, pos.Y, pnlLineNumbers.Width - 6, richTextBox1.Font.Height + 4);
                e.Graphics.DrawString((i + 1).ToString(), richTextBox1.Font, brush, rect, format);
            }
        }

        private void ToMauCuPhap()
        {
            _isHighlighting = true;

            int selStart = richTextBox1.SelectionStart;
            int selLength = richTextBox1.SelectionLength;

            try
            {
                LockWindowUpdate(richTextBox1.Handle);

                string text = richTextBox1.Text;

                // Đặt lại toàn bộ màu mặc định
                richTextBox1.Select(0, text.Length);
                richTextBox1.SelectionColor = Color.Black;

                // 1. Từ khóa -> Blue
                string keywordPattern = @"\b(int|float|char|void|if|else|for|while|return|include|main)\b";
                foreach (Match m in Regex.Matches(text, keywordPattern))
                {
                    richTextBox1.Select(m.Index, m.Length);
                    richTextBox1.SelectionColor = Color.Blue;
                }

                // 2. Chuỗi trong dấu ngoặc kép -> Brown
                string stringPattern = @"""([^""\\]|\\.)*""";
                foreach (Match m in Regex.Matches(text, stringPattern))
                {
                    richTextBox1.Select(m.Index, m.Length);
                    richTextBox1.SelectionColor = Color.Brown;
                }

                // 3. Chú thích 1 dòng & nhiều dòng -> Green
                string commentPattern = @"//.*?$|/\*[\s\S]*?\*/";
                foreach (Match m in Regex.Matches(text, commentPattern, RegexOptions.Multiline))
                {
                    richTextBox1.Select(m.Index, m.Length);
                    richTextBox1.SelectionColor = Color.Green;
                }
            }
            finally
            {
                richTextBox1.Select(selStart, selLength);
                richTextBox1.SelectionColor = Color.Black;
                LockWindowUpdate(IntPtr.Zero);
                _isHighlighting = false;
            }
        }

        #endregion

        #region 3. Biên dịch (F6) & Thực thi (F5)

        private void biênDichToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            BienDichFile(out _);
        }

        private void thưcThiToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            if (BienDichFile(out string? exePath) && !string.IsNullOrEmpty(exePath))
            {
                ChayFileExe(exePath);
            }
        }

        private bool BienDichFile(out string? exePath)
        {
            exePath = null;

            // Nếu file chưa được lưu -> mở hộp thoại lưu file
            if (!LuuFile(forceDialog: false))
                return false;

            string sourceFile = _currentFilePath!;
            string dir = Path.GetDirectoryName(sourceFile)!;
            string fileNameNoExt = Path.GetFileNameWithoutExtension(sourceFile);
            exePath = Path.Combine(dir, fileNameNoExt + ".exe");

            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = GCC_PATH,
                    Arguments = $"\"{sourceFile}\" -o \"{exePath}\"",
                    RedirectStandardError = true,
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    StandardErrorEncoding = Encoding.UTF8,
                    StandardOutputEncoding = Encoding.UTF8
                };

                using var process = Process.Start(psi);
                if (process == null)
                {
                    SetStatus("Không thể khởi chạy trình biên dịch gcc.exe.", Color.Red);
                    return false;
                }

                string stderr = process.StandardError.ReadToEnd();
                process.WaitForExit();

                if (process.ExitCode == 0)
                {
                    SetStatus("Compilation succeeded.", Color.Green);
                    return true;
                }
                else
                {
                    SetStatus(stderr.Trim(), Color.Red);
                    return false;
                }
            }
            catch (Exception ex)
            {
                SetStatus($"Lỗi gọi gcc.exe: {ex.Message} (Kiểm tra lại biến môi trường PATH)", Color.Red);
                return false;
            }
        }

        private void ChayFileExe(string exePath)
        {
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = exePath,
                    WorkingDirectory = Path.GetDirectoryName(exePath)!,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    StandardOutputEncoding = Encoding.UTF8,
                    StandardErrorEncoding = Encoding.UTF8
                };

                using var process = Process.Start(psi);
                if (process == null) return;

                if (!process.WaitForExit(5000))
                {
                    process.Kill();
                    SetStatus("Chương trình chạy quá thời gian (Timeout 5s).", Color.Red);
                    return;
                }

                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();

                if (!string.IsNullOrWhiteSpace(error))
                {
                    SetStatus(error.Trim(), Color.Red);
                }
                else
                {
                    string result = string.IsNullOrEmpty(output) ? "(Chương trình kết thúc, không có dữ liệu xuất)" : output.TrimEnd();
                    SetStatus(result, Color.Green);
                }
            }
            catch (Exception ex)
            {
                SetStatus("Lỗi thực thi: " + ex.Message, Color.Red);
            }
        }

        private void SetStatus(string message, Color color)
        {
            tsslTrangThai.ForeColor = color;
            tsslTrangThai.Text = message;
        }

        #endregion
    }
}
