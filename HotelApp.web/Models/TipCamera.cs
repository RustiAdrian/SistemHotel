using System.ComponentModel.DataAnnotations;

namespace HotelApp.Web.Models
{
    public class TipCamera
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "Denumirea este obligatorie.")]
        [StringLength(50)]
        public string Denumire { get; set; } 

        [Range(50, 5000, ErrorMessage = "Prețul trebuie să fie între 50 și 5000 RON.")]
        public decimal PretPeNoapte { get; set; }

        public ICollection<Camera>? Camere { get; set; }
    }
}