namespace IslandDrive.Web.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public int VehicleId { get; set; }
        public DateTime PickUp { get; set; }
        public DateTime Return { get; set; }
    }
}
