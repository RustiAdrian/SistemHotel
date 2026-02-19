using System.ComponentModel.DataAnnotations;

namespace HotelApp.Web.Models
{
    public class Client
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "Numele clientului este obligatoriu.")]
        [StringLength(100)]
        public string NumeComplet { get; set; }

        [Required]
        [EmailAddress(ErrorMessage = "Format de email invalid.")]
        public string Email { get; set; }

        [Required]
        [Phone(ErrorMessage = "Număr de telefon invalid.")]
        public string Telefon { get; set; }

        public ICollection<Rezervare>? Rezervari { get; set; }
    }
}