using System;
using System.Collections.Generic;

namespace QLiThuVien.Models;

public partial class CuonSach
{
    public string MaVach { get; set; } = null!;

    public int MaSach { get; set; }

    public string? ViTriSach { get; set; }

    public string? TrangThai { get; set; }

    public DateOnly? NgayNhapSach { get; set; }

    public virtual Sach MaSachNavigation { get; set; } = null!;

    public virtual ICollection<PhieuMuon> PhieuMuons { get; set; } = new List<PhieuMuon>();

    public virtual ThanhLy? ThanhLy { get; set; }
}
