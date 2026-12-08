using System;
using System.Collections.Generic;

namespace Lab_ASM_4._3
{
    public class QuanLyQuyTien
    {
        public static readonly long[] CacMenhGia =
        {
            500000, 200000, 100000, 50000, 20000, 10000, 5000, 2000, 1000
        };

        private readonly Dictionary<long, int> _ketTien;
        private readonly List<GiaoDich> _danhSachGiaoDich;

        public long SoDuHienTai { get; private set; }

        public IReadOnlyList<GiaoDich> DanhSachGiaoDich => _danhSachGiaoDich;

        public QuanLyQuyTien()
        {
            _ketTien = new Dictionary<long, int>();
            foreach (long mg in CacMenhGia)
            {
                _ketTien[mg] = 0;
            }

            _danhSachGiaoDich = new List<GiaoDich>();
            SoDuHienTai = 0;
        }

        public Dictionary<long, int> LayBanSaoKetTien()
        {
            return new Dictionary<long, int>(_ketTien);
        }

        public GiaoDich NopTien(string maGD, long soTien, string ghiChu, Dictionary<long, int> soToNop)
        {
            foreach (var item in soToNop)
            {
                if (item.Value > 0 && _ketTien.ContainsKey(item.Key))
                {
                    _ketTien[item.Key] += item.Value;
                }
            }

            SoDuHienTai += soTien;

            GiaoDich gd = new GiaoDich
            {
                STT = _danhSachGiaoDich.Count + 1,
                MaGD = maGD,
                HinhThuc = "Nộp tiền",
                SoTien = soTien,
                GhiChu = ghiChu
            };
            _danhSachGiaoDich.Add(gd);
            return gd;
        }

        public GiaoDich RutTien(string maGD, long soTien, string ghiChu, Dictionary<long, int> soToRut)
        {
            foreach (var item in soToRut)
            {
                if (item.Value > 0 && _ketTien.ContainsKey(item.Key))
                {
                    _ketTien[item.Key] -= item.Value;
                }
            }

            SoDuHienTai -= soTien;

            GiaoDich gd = new GiaoDich
            {
                STT = _danhSachGiaoDich.Count + 1,
                MaGD = maGD,
                HinhThuc = "Rút tiền",
                SoTien = soTien,
                GhiChu = ghiChu
            };
            _danhSachGiaoDich.Add(gd);
            return gd;
        }

        // Quay lui có cắt nhánh theo tổng tiền tối đa còn lại để tránh bẫy tham lam (VD: có 1 tờ 500k, 3 tờ 200k, rút 600k)
        public Dictionary<long, int>? TimToHopRutTien(long soTienCanRut)
        {
            if (soTienCanRut <= 0 || soTienCanRut % 1000 != 0 || soTienCanRut > SoDuHienTai)
            {
                return null;
            }

            int n = CacMenhGia.Length;
            int[] tonKet = new int[n];
            for (int i = 0; i < n; i++)
            {
                tonKet[i] = _ketTien[CacMenhGia[i]];
            }

            long[] tongToiDaTuViTri = new long[n + 1];
            for (int i = n - 1; i >= 0; i--)
            {
                tongToiDaTuViTri[i] = tongToiDaTuViTri[i + 1] + CacMenhGia[i] * tonKet[i];
            }

            int[] ketQuaTam = new int[n];
            if (!ThuChonMenhGia(0, soTienCanRut, tonKet, tongToiDaTuViTri, ketQuaTam))
            {
                return null;
            }

            Dictionary<long, int> ketQua = new Dictionary<long, int>();
            for (int i = 0; i < n; i++)
            {
                if (ketQuaTam[i] > 0)
                {
                    ketQua[CacMenhGia[i]] = ketQuaTam[i];
                }
            }
            return ketQua;
        }

        private bool ThuChonMenhGia(int viTri, long soTienConLai, int[] tonKet, long[] tongToiDaTuViTri, int[] ketQuaTam)
        {
            if (soTienConLai == 0)
            {
                return true;
            }

            if (viTri >= CacMenhGia.Length || soTienConLai > tongToiDaTuViTri[viTri])
            {
                return false;
            }

            long menhGia = CacMenhGia[viTri];
            int soToToiDa = (int)Math.Min(tonKet[viTri], soTienConLai / menhGia);

            for (int soTo = soToToiDa; soTo >= 0; soTo--)
            {
                long conLai = soTienConLai - soTo * menhGia;

                // Nếu giảm số tờ hiện tại khiến phần tiền còn lại vượt quá tổng các mệnh giá nhỏ hơn thì dừng nhánh này luôn
                if (conLai > tongToiDaTuViTri[viTri + 1])
                {
                    break;
                }

                ketQuaTam[viTri] = soTo;
                if (ThuChonMenhGia(viTri + 1, conLai, tonKet, tongToiDaTuViTri, ketQuaTam))
                {
                    return true;
                }
            }

            ketQuaTam[viTri] = 0;
            return false;
        }
    }
}
