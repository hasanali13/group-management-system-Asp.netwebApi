namespace GroupBooking.src.GroupBooking.Domain.Entities
{
    public class Umrahpackage
    {
        public Guid UmrahpackgeId { get; set; }

        public string packgeName { get; set; }

        public string packgeType { get; set; }

        public int  Durations { get; set; }

        public int Price { get; set; }

        public int Capacity { get; set; }

        public string MeccaHotel { get; set; } 

        public string MedinaHotel { get; set; }

        public DateOnly DepartureDate { get;set; }

        public DateOnly ReturnDate { get;set; }

        public string PackageDescription { get; set; }

    }
}
