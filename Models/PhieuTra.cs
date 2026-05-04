using System;
using System.Collections.Generic;

namespace QLiThuVien.Models;

public partial class PhieuTra
{
    public int MaPhieuTra { get; set; }

    public int? MaPhieuMuon { get; set; }

    public DateTime? NgayTra { get; set; }

    public string? TinhTrangTra { get; set; }

    public virtual PhieuMuon? MaPhieuMuonNavigation { get; set; }
}
