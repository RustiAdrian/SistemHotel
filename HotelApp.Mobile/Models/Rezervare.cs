namespace HotelApp.Mobile.Models
{
    public class Rezervare
    {
        public int ID { get; set; }
        public DateTime DataCheckIn { get; set; }
        public DateTime DataCheckOut { get; set; }

        public int ClientID { get; set; }
        public int CameraID { get; set; }

        public bool CuMicDejun { get; set; }
        public bool CuCuratenie { get; set; }
    }
}