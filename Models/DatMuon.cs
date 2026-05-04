using System;
using System.Collections.Generic;

namespace QLiThuVien.Models;

public partial class DatMuon
{
    public int MaDatMuon { get; set; }

    public string? MaSv { get; set; }

    public int? MaSach { get; set; }

    public DateTime? ThoiGianDat { get; set; }

    public string? TrangThaiDat { get; set; }

    public virtual Sach? MaSachNavigation { get; set; }

    public virtual TheThuVien? MaSvNavigation { get; set; }
}
