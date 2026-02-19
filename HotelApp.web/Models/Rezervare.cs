using System.ComponentModel.DataAnnotations;

namespace HotelApp.Web.Models
{
    public class Rezervare
    {
        public int ID { get; set; }

        [Required]
        public DateTime DataCheckIn { get; set; }

        [Required]
        public DateTime DataCheckOut { get; set; }

        public int ClientID { get; set; }
        public Client? Client { get; set; }

        public int CameraID { get; set; }
        public Camera? Camera { get; set; }

        public Factura? Factura { get; set; }

        public bool CuMicDejun { get; set; }
        public bool CuCuratenie { get; set; }
    }
}