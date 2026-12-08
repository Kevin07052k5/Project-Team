using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace Lab_ASM_4._3
{
    public partial class Form1 : Form
    {
        private readonly QuanLyQuyTien _quyTien = new QuanLyQuyTien();
        private bool _dangFormatSoTien;

        public Form1()
        {
            InitializeComponent();
            KhoiTaoGiaoDien();
        }

        private void KhoiTaoGiaoDien()
        {
            if (cboHinhThuc.Items.Count > 0)
            {
                cboHinhThuc.SelectedIndex = 0;
            }

            txtSoDu.Text = "0";
            colSoTien.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            foreach (DataGridViewColumn col in dgvGiaoDich.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            txtSoTien.KeyPress += TxtSoTien_KeyPress;
            txtSoTien.KeyDown += TxtSoTien_KeyDown;
            txtSoTien.TextChanged += TxtSoTien_TextChanged;
            btnThem.Click += BtnThem_Click;
            mnuBangke.Click += MnuBangke_Click;
        }

        private void TxtSoTien_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void TxtSoTien_KeyDown(object? sender, KeyEventArgs e)
        {
            if (txtSoTien.SelectionLength > 0)
            {
                return;
            }

            if (e.KeyCode == Keys.Back &&
                txtSoTien.SelectionStart > 0 &&
                txtSoTien.Text[txtSoTien.SelectionStart - 1] == ',')
            {
                txtSoTien.SelectionStart--;
            }
            else if (e.KeyCode == Keys.Delete &&
                     txtSoTien.SelectionStart < txtSoTien.Text.Length &&
                     txtSoTien.Text[txtSoTien.SelectionStart] == ',')
            {
                txtSoTien.SelectionStart++;
            }
        }

        private void TxtSoTien_TextChanged(object? sender, EventArgs e)
        {
            if (_dangFormatSoTien)
            {
                return;
            }

            _dangFormatSoTien = true;
            try
            {
                string raw = txtSoTien.Text;
                int viTriConTroCu = txtSoTien.SelectionStart;

                // Đếm số chữ số nằm bên trái con trỏ để khôi phục đúng vị trí sau khi chèn dấu phẩy
                int soChuSoBenTrai = 0;
                for (int i = 0; i < viTriConTroCu && i < raw.Length; i++)
                {
                    if (char.IsDigit(raw[i]))
                    {
                        soChuSoBenTrai++;
                    }
                }

                StringBuilder sb = new StringBuilder();
                foreach (char c in raw)
                {
                    if (char.IsDigit(c) && sb.Length < 15)
                    {
                        sb.Append(c);
                    }
                }

                string chiSo = sb.ToString();
                if (chiSo.Length == 0)
                {
                    if (raw.Length > 0)
                    {
                        txtSoTien.Text = string.Empty;
                    }
                    return;
                }

                if (soChuSoBenTrai > chiSo.Length)
                {
                    soChuSoBenTrai = chiSo.Length;
                }

                long giaTri = long.Parse(chiSo, CultureInfo.InvariantCulture);
                int soKhongDauBiCat = chiSo.Length - giaTri.ToString(CultureInfo.InvariantCulture).Length;
                if (soKhongDauBiCat > 0)
                {
                    soChuSoBenTrai = Math.Max(0, soChuSoBenTrai - soKhongDauBiCat);
                    if (giaTri == 0)
                    {
                        soChuSoBenTrai = 1;
                    }
                }

                string daFormat = giaTri.ToString("#,##0", CultureInfo.InvariantCulture);
                if (daFormat == raw)
                {
                    return;
                }

                txtSoTien.Text = daFormat;

                int viTriMoi = 0;
                if (soChuSoBenTrai > 0)
                {
                    int dem = 0;
                    for (int i = 0; i < daFormat.Length; i++)
                    {
                        if (char.IsDigit(daFormat[i]))
                        {
                            dem++;
                            if (dem == soChuSoBenTrai)
                            {
                                viTriMoi = i + 1;
                                break;
                            }
                        }
                    }
                }

                txtSoTien.SelectionStart = viTriMoi;
            }
            finally
            {
                _dangFormatSoTien = false;
            }
        }

        private void BtnThem_Click(object? sender, EventArgs e)
        {
            string maGD = txtMGD.Text.Trim();
            if (string.IsNullOrEmpty(maGD))
            {
                MessageBox.Show(
                    "Vui lòng nhập mã giao dịch (MGD)!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtMGD.Focus();
                return;
            }

            string chuoiSoTien = txtSoTien.Text.Replace(",", "").Trim();
            if (string.IsNullOrEmpty(chuoiSoTien))
            {
                MessageBox.Show(
                    "Vui lòng nhập số tiền giao dịch!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtSoTien.Focus();
                return;
            }

            if (!long.TryParse(chuoiSoTien, NumberStyles.None, CultureInfo.InvariantCulture, out long soTien) || soTien <= 0)
            {
                MessageBox.Show(
                    "Số tiền giao dịch phải là số nguyên dương lớn hơn 0!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtSoTien.Focus();
                txtSoTien.SelectAll();
                return;
            }

            if (soTien % 1000 != 0)
            {
                MessageBox.Show(
                    "Số tiền giao dịch phải là bội số của 1,000 VNĐ!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtSoTien.Focus();
                txtSoTien.SelectAll();
                return;
            }

            string ghiChu = txtGhiChu.Text.Trim();
            bool laNopTien = cboHinhThuc.SelectedIndex == 0;

            if (laNopTien)
            {
                using (Form2 frmBangKe = new Form2(CheDoBangKe.NopTien, soTien))
                {
                    if (frmBangKe.ShowDialog(this) == DialogResult.OK)
                    {
                        GiaoDich gd = _quyTien.NopTien(maGD, soTien, ghiChu, frmBangKe.KetQuaSoTo);
                        ThemDongGiaoDich(gd);
                        CapNhatSoDu();
                        ResetOInput();
                    }
                }
            }
            else
            {
                if (soTien > _quyTien.SoDuHienTai)
                {
                    MessageBox.Show(
                        "Số dư hiện tại không đủ để thực hiện giao dịch rút tiền!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtSoTien.Focus();
                    return;
                }

                Dictionary<long, int>? toHopRut = _quyTien.TimToHopRutTien(soTien);
                if (toHopRut == null)
                {
                    MessageBox.Show(
                        "Số lượng và mệnh giá tiền mặt hiện có không đáp ứng được số tiền cần rút!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtSoTien.Focus();
                    return;
                }

                using (Form2 frmBangKe = new Form2(CheDoBangKe.RutTien, soTien, toHopRut))
                {
                    if (frmBangKe.ShowDialog(this) == DialogResult.OK)
                    {
                        GiaoDich gd = _quyTien.RutTien(maGD, soTien, ghiChu, toHopRut);
                        ThemDongGiaoDich(gd);
                        CapNhatSoDu();
                        ResetOInput();
                    }
                }
            }
        }

        private void MnuBangke_Click(object? sender, EventArgs e)
        {
            using (Form2 frmBangKe = new Form2(CheDoBangKe.ThongKe, _quyTien.SoDuHienTai, _quyTien.LayBanSaoKetTien()))
            {
                frmBangKe.ShowDialog(this);
            }
        }

        private void ThemDongGiaoDich(GiaoDich gd)
        {
            dgvGiaoDich.Rows.Add(
                gd.STT,
                gd.MaGD,
                gd.SoTien.ToString("#,##0", CultureInfo.InvariantCulture));
        }

        private void CapNhatSoDu()
        {
            txtSoDu.Text = _quyTien.SoDuHienTai.ToString("#,##0", CultureInfo.InvariantCulture);
        }

        private void ResetOInput()
        {
            txtMGD.Clear();
            txtSoTien.Clear();
            txtGhiChu.Clear();
            txtMGD.Focus();
        }

        private void label5_Click(object? sender, EventArgs e)
        {
        }
    }
}
