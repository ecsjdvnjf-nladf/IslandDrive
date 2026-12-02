namespace IslandDrive.Web.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public int VehicleId { get; set; }
        public string CustomerId { get; set; } = "";
        public ApplicationUser? Customer { get; set; }
        public string? CheckoutAgentId { get; set; }
        public ApplicationUser? CheckoutAgent { get; set; }
        public string? CheckinAgentId { get; set; }
        public ApplicationUser? CheckinAgent { get; set; }
        public string Status { get; set; } = "Booked";
        public DateTime PickUp { get; set; }
        public DateTime Return { get; set; }
    }
}
