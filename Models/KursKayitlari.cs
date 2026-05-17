using System;
using System.Collections.Generic;

namespace Web.Models;

public partial class KursKayitlari
{
    public int Id { get; set; }

    public int OgrenciId { get; set; }

    public int KursId { get; set; }

    public virtual Kurslar Kurs { get; set; } = null!;

    public virtual Kullanicilar Ogrenci { get; set; } = null!;
}
