using System;
using System.Collections.Generic;

namespace QLiThuVien.Models;

public partial class Sach
{
    public int MaSach { get; set; }

    public string TenSach { get; set; } = null!;

    public string? TacGia { get; set; }

    public string? NhaXuatBan { get; set; }

    public int? NamXuatBan { get; set; }

    public string? MoTa { get; set; }

    public string? AnhBia { get; set; }

    public virtual ICollection<CuonSach> CuonSaches { get; set; } = new List<CuonSach>();

    public virtual ICollection<DatMuon> DatMuons { get; set; } = new List<DatMuon>();
}
