namespace Lab_ASM_4._3
{
    public enum CheDoBangKe
    {
        NopTien,
        RutTien,
        ThongKe
    }

    public class GiaoDich
    {
        public int STT { get; set; }
        public string MaGD { get; set; } = string.Empty;
        public string HinhThuc { get; set; } = string.Empty;
        public long SoTien { get; set; }
        public string GhiChu { get; set; } = string.Empty;
    }
}
