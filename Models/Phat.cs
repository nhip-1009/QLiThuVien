using System;
using System.Collections.Generic;

namespace QLiThuVien.Models;

public partial class Phat
{
    public int MaPhat { get; set; }

    public int? MaPhieuMuon { get; set; }

    public decimal? SoTien { get; set; }

    public string? LyDo { get; set; }

    public DateTime? NgayTao { get; set; }

    public string? TrangThaiThanhToan { get; set; }

    public virtual PhieuMuon? MaPhieuMuonNavigation { get; set; }
}
