using System;
using System.Collections.Generic;

namespace Web.Models;

public partial class Odevler
{
    public int Id { get; set; }

    public int KursId { get; set; }

    public string OdevAdi { get; set; } = null!;

    public string? Aciklama { get; set; }

    public DateTime TeslimTarihi { get; set; }

    public virtual Kurslar Kurs { get; set; } = null!;

    public virtual ICollection<OdevTeslimleri> OdevTeslimleris { get; set; } = new List<OdevTeslimleri>();
}
