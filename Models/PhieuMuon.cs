using System;
using System.Collections.Generic;

namespace QLiThuVien.Models;

public partial class PhieuMuon
{
    public int MaPhieuMuon { get; set; }

    public string MaVach { get; set; } = null!;

    public string MaSv { get; set; } = null!;

    public int? MaNguoiDung { get; set; }

    public DateTime? NgayMuon { get; set; }

    public DateTime NgayHenTra { get; set; }

    public string? TrangThai { get; set; }

    public virtual NguoiDung? MaNguoiDungNavigation { get; set; }

    public virtual TheThuVien MaSvNavigation { get; set; } = null!;

    public virtual CuonSach MaVachNavigation { get; set; } = null!;

    public virtual ICollection<Phat> Phats { get; set; } = new List<Phat>();

    public virtual PhieuTra? PhieuTra { get; set; }
}
