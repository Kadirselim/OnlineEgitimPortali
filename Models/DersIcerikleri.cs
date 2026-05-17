using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Web.Models;

[Table("DersIcerikleris")]
public class DersIcerikleri
{
    [Key]
    [Column("id")] 
    public int Id { get; set; }

    public string Baslik { get; set; } = null!;

    public string? VideoUrl { get; set; }

    public string? MetinIcerik { get; set; }

    public int Sira { get; set; }

    public int KursId { get; set; }
    public string? PdfUrl { get; set; }
}