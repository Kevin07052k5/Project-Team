using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace Lab_ASM_4._3
{
    public partial class Form2 : Form
    {
        private readonly CheDoBangKe _cheDo;
        private readonly long _tongSoTien;
        private readonly Dictionary<long, int>? _duLieuSoTo;
        private TextBox? _txtDangSua;

        public Dictionary<long, int> KetQuaSoTo { get; private set; } = new Dictionary<long, int>();

        public Form2()
        {
            InitializeComponent();
            _cheDo = CheDoBangKe.ThongKe;

            btnLuu.Click += BtnLuu_Click;
            dvgBangKe.EditingControlShowing += DvgBangKe_EditingControlShowing;
            dvgBangKe.CellEndEdit += DvgBangKe_CellEndEdit;
            dvgBangKe.DataError += DvgBangKe_DataError;
        }

        public Form2(CheDoBangKe cheDo, long tongSoTien, Dictionary<long, int>? duLieuSoTo = null)
            : this()
        {
            _cheDo = cheDo;
            _tongSoTien = tongSoTien;
            _duLieuSoTo = duLieuSoTo;
        }

        private void Form2_Load(object? sender, EventArgs e)
        {
            // Gán rõ BackColor cho TextBox ReadOnly để WinForms hiển thị đúng màu ForeColor (Xanh / Đỏ / Đen)
            txtTongCong.BackColor = SystemColors.Control;

            foreach (DataGridViewColumn col in dvgBangKe.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            dvgBangKe.Rows.Clear();

            switch (_cheDo)
            {
                case CheDoBangKe.NopTien:
                    KhoiTaoCheDoNopTien();
                    break;

                case CheDoBangKe.RutTien:
                    KhoiTaoCheDoRutTien();
                    break;

                case CheDoBangKe.ThongKe:
                    KhoiTaoCheDoThongKe();
                    break;
            }
        }

        private void KhoiTaoCheDoNopTien()
        {
            dvgBangKe.ReadOnly = false;
            colMenhGia.ReadOnly = true;
            colSoTo.ReadOnly = false;
            colThanhTien.ReadOnly = true;

            txtTongSoTien.Text = DinhDangTien(_tongSoTien);

            foreach (long mg in QuanLyQuyTien.CacMenhGia)
            {
                if (mg <= _tongSoTien)
                {
                    int idx = dvgBangKe.Rows.Add($"{mg}VND", 0, 0);
                    dvgBangKe.Rows[idx].Tag = mg;
                }
            }

            CapNhatTongCongNopTien(false);
        }

        private void KhoiTaoCheDoRutTien()
        {
            dvgBangKe.ReadOnly = true;
            colSoTo.ReadOnly = true;

            txtTongSoTien.Text = DinhDangTien(_tongSoTien);

            foreach (long mg in QuanLyQuyTien.CacMenhGia)
            {
                if (_duLieuSoTo != null && _duLieuSoTo.TryGetValue(mg, out int soTo) && soTo > 0)
                {
                    int idx = dvgBangKe.Rows.Add($"{mg}VND", soTo, mg * soTo);
                    dvgBangKe.Rows[idx].Tag = mg;
                }
            }

            txtTongCong.Text = DinhDangTien(_tongSoTien);
            txtTongCong.ForeColor = Color.Black;
            btnLuu.Enabled = true;
        }

        private void KhoiTaoCheDoThongKe()
        {
            dvgBangKe.ReadOnly = true;
            colSoTo.ReadOnly = true;

            long tongTien = 0;
            foreach (long mg in QuanLyQuyTien.CacMenhGia)
            {
                int soTo = (_duLieuSoTo != null && _duLieuSoTo.TryGetValue(mg, out int sl)) ? sl : 0;
                long thanhTien = mg * soTo;
                tongTien += thanhTien;

                int idx = dvgBangKe.Rows.Add($"{mg}VND", soTo, thanhTien);
                dvgBangKe.Rows[idx].Tag = mg;
            }

            txtTongSoTien.Text = DinhDangTien(tongTien);
            txtTongCong.Text = DinhDangTien(tongTien);
            txtTongCong.ForeColor = Color.Red;
            btnLuu.Enabled = false;
        }

        private void DvgBangKe_EditingControlShowing(object? sender, DataGridViewEditingControlShowingEventArgs e)
        {
            HuyDangKyOChinhSua();

            if (_cheDo == CheDoBangKe.NopTien &&
                dvgBangKe.CurrentCell != null &&
                dvgBangKe.CurrentCell.ColumnIndex == colSoTo.Index &&
                e.Control is TextBox tb)
            {
                _txtDangSua = tb;
                _txtDangSua.TextChanged += TxtDangSua_TextChanged;
            }
        }

        private void TxtDangSua_TextChanged(object? sender, EventArgs e)
        {
            if (_cheDo != CheDoBangKe.NopTien || _txtDangSua == null || dvgBangKe.CurrentCell == null)
            {
                return;
            }

            if (dvgBangKe.CurrentCell.ColumnIndex != colSoTo.Index)
            {
                return;
            }

            DataGridViewRow row = dvgBangKe.Rows[dvgBangKe.CurrentCell.RowIndex];
            if (row.Tag is not long menhGia)
            {
                return;
            }

            string raw = _txtDangSua.Text.Trim();
            if (string.IsNullOrEmpty(raw))
            {
                row.Cells[colThanhTien.Index].Value = 0L;
                CapNhatTongCongNopTien(false);
                return;
            }

            if (int.TryParse(raw, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int soTo) &&
                soTo >= 0 && soTo <= 1_000_000_000)
            {
                row.Cells[colThanhTien.Index].Value = menhGia * soTo;
                CapNhatTongCongNopTien(false);
            }
            else
            {
                row.Cells[colThanhTien.Index].Value = 0L;
                CapNhatTongCongNopTien(true);
            }
        }

        private void DvgBangKe_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
            HuyDangKyOChinhSua();

            if (_cheDo != CheDoBangKe.NopTien || e.RowIndex < 0 || e.ColumnIndex != colSoTo.Index)
            {
                return;
            }

            DataGridViewRow row = dvgBangKe.Rows[e.RowIndex];
            if (row.Tag is not long menhGia)
            {
                return;
            }

            string raw = row.Cells[colSoTo.Index].Value?.ToString()?.Trim() ?? string.Empty;
            int soTo = 0;

            if (!string.IsNullOrEmpty(raw))
            {
                if (!int.TryParse(raw, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out soTo) ||
                    soTo < 0 || soTo > 1_000_000_000)
                {
                    MessageBox.Show(
                        "Số tờ phải là số nguyên lớn hơn hoặc bằng 0!",
                        "Dữ liệu không hợp lệ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    soTo = 0;
                }
            }

            row.Cells[colSoTo.Index].Value = soTo;
            row.Cells[colThanhTien.Index].Value = menhGia * soTo;
            CapNhatTongCongNopTien(false);
        }

        private void DvgBangKe_DataError(object? sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }

        private void CapNhatTongCongNopTien(bool coDuLieuLoi)
        {
            long tongCong = 0;
            foreach (DataGridViewRow row in dvgBangKe.Rows)
            {
                object? giaTriO = row.Cells[colThanhTien.Index].Value;
                if (giaTriO != null && long.TryParse(giaTriO.ToString(), out long tt))
                {
                    tongCong += tt;
                }
            }

            txtTongCong.Text = DinhDangTien(tongCong);

            if (tongCong < _tongSoTien)
            {
                txtTongCong.ForeColor = Color.Green;
                btnLuu.Enabled = false;
            }
            else if (tongCong > _tongSoTien)
            {
                txtTongCong.ForeColor = Color.Red;
                btnLuu.Enabled = false;
            }
            else
            {
                txtTongCong.ForeColor = Color.Black;
                btnLuu.Enabled = !coDuLieuLoi;
            }
        }

        private void BtnLuu_Click(object? sender, EventArgs e)
        {
            if (_cheDo == CheDoBangKe.NopTien)
            {
                dvgBangKe.EndEdit();

                Dictionary<long, int> soToDaNhap = new Dictionary<long, int>();
                long tongKiemTra = 0;

                foreach (DataGridViewRow row in dvgBangKe.Rows)
                {
                    if (row.Tag is not long menhGia)
                    {
                        continue;
                    }

                    string raw = row.Cells[colSoTo.Index].Value?.ToString()?.Trim() ?? "0";
                    if (!int.TryParse(raw, NumberStyles.None, CultureInfo.InvariantCulture, out int soTo) || soTo < 0)
                    {
                        MessageBox.Show(
                            "Dữ liệu số tờ không hợp lệ, vui lòng kiểm tra lại!",
                            "Thông báo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    if (soTo > 0)
                    {
                        soToDaNhap[menhGia] = soTo;
                        tongKiemTra += menhGia * soTo;
                    }
                }

                if (tongKiemTra != _tongSoTien)
                {
                    CapNhatTongCongNopTien(false);
                    return;
                }

                KetQuaSoTo = soToDaNhap;
                MessageBox.Show(
                    "Đã lưu giao dịch nộp tiền thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            else if (_cheDo == CheDoBangKe.RutTien)
            {
                MessageBox.Show(
                    "Đã thực hiện giao dịch rút tiền thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private void HuyDangKyOChinhSua()
        {
            if (_txtDangSua != null)
            {
                _txtDangSua.TextChanged -= TxtDangSua_TextChanged;
                _txtDangSua = null;
            }
        }

        private static string DinhDangTien(long soTien)
        {
            return soTien.ToString("#,##0", CultureInfo.InvariantCulture);
        }
    }
}
