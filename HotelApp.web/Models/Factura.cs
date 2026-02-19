using System.ComponentModel.DataAnnotations;

namespace HotelApp.Web.Models
{
    public class Factura
    {
        public int ID { get; set; }

        [Required]
        public decimal SumaTotala { get; set; }

        public DateTime DataEmiterii { get; set; }

        public bool EsteAchitata { get; set; }

        public int RezervareID { get; set; }
        public Rezervare? Rezervare { get; set; }
    }
}