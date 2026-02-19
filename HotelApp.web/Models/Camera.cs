using System.ComponentModel.DataAnnotations;

namespace HotelApp.Web.Models
{
    public class Camera
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "Numărul camerei este obligatoriu.")]
        [StringLength(10)]
        public string NumarCamera { get; set; } 

        public int Etaj { get; set; }

        public int TipCameraID { get; set; }
        public TipCamera? TipCamera { get; set; }

        public ICollection<Rezervare>? Rezervari { get; set; }
    }
}