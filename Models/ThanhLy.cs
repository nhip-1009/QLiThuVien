using System;
using System.Collections.Generic;

namespace QLiThuVien.Models;

public partial class ThanhLy
{
    public int MaThanhLy { get; set; }

    public string? MaVach { get; set; }

    public DateOnly? NgayThanhLy { get; set; }

    public string? LyDoThanhLy { get; set; }

    public virtual CuonSach? MaVachNavigation { get; set; }
}
