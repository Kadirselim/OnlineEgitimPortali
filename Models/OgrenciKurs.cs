using System.ComponentModel.DataAnnotations;

namespace Web.Models
{
    public class OgrenciKurs
    {
        [Key]
        public int Id { get; set; }
        public int OgrenciId { get; set; }
        public int KursId { get; set; }
    }
}