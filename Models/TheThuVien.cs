using System;
using System.Collections.Generic;

namespace QLiThuVien.Models;

public partial class TheThuVien
{
    public string MaSv { get; set; } = null!;

    public bool? DangHoatDong { get; set; }

    public int? MaNguoiDung { get; set; }

    public virtual ICollection<DatMuon> DatMuons { get; set; } = new List<DatMuon>();

    public virtual NguoiDung? MaNguoiDungNavigation { get; set; }

    public virtual ICollection<PhieuMuon> PhieuMuons { get; set; } = new List<PhieuMuon>();

    public virtual ICollection<ThongBao> ThongBaos { get; set; } = new List<ThongBao>();
}
