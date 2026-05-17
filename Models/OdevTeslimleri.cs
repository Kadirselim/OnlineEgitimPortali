using System;
using System.Collections.Generic;

namespace Web.Models;

public partial class OdevTeslimleri
{
    public int Id { get; set; }

    public int OdevId { get; set; }

    public int OgrenciId { get; set; }

    public string Dosya { get; set; } = null!;

    public decimal? Puan { get; set; }

    public virtual Odevler Odev { get; set; } = null!;

    public virtual Kullanicilar Ogrenci { get; set; } = null!;
}
