using System;
using System.Collections.Generic;

namespace QLiThuVien.Models;

public partial class ThongBao
{
    public int Id { get; set; }

    public string? MaSv { get; set; }

    public string? NoiDungThongBao { get; set; }

    public DateTime? ThoiGian { get; set; }

    public string? TrangThai { get; set; }

    public virtual TheThuVien? MaSvNavigation { get; set; }
}
