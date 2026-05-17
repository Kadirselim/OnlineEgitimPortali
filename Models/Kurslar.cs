using System;
using System.Collections.Generic;

namespace Web.Models;

public partial class Kurslar
{
    public int Id { get; set; }

    public int OgretmenId { get; set; }

    public string KursAdi { get; set; } = null!;

    public string? Aciklama { get; set; }

    public string? Kategori { get; set; }

    public virtual ICollection<Dersler> Derslers { get; set; } = new List<Dersler>();

    public virtual ICollection<KursKayitlari> KursKayitlaris { get; set; } = new List<KursKayitlari>();

    public virtual ICollection<Odevler> Odevlers { get; set; } = new List<Odevler>();

    public virtual Kullanicilar Ogretmen { get; set; } = null!;
}