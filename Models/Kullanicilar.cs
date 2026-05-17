using System;
using System.Collections.Generic;

namespace Web.Models;

public partial class Kullanicilar
{
    public int Id { get; set; }

    public string Ad { get; set; } = null!;

    public string Soyad { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Sifre { get; set; } = null!;

    public string Rol { get; set; } = null!;

    public virtual ICollection<KursKayitlari> KursKayitlaris { get; set; } = new List<KursKayitlari>();

    public virtual ICollection<Kurslar> Kurslars { get; set; } = new List<Kurslar>();

    public virtual ICollection<OdevTeslimleri> OdevTeslimleris { get; set; } = new List<OdevTeslimleri>();
}
