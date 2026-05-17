using System;
using System.Collections.Generic;

namespace Web.Models;

public partial class Dersler
{
    public int Id { get; set; }

    public int KursId { get; set; }

    public string DersAdi { get; set; } = null!;

    public string? VideoLinki { get; set; }

    public string? DosyaLinki { get; set; }

    public virtual Kurslar Kurs { get; set; } = null!;
}
