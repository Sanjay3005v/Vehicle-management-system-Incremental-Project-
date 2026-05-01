namespace dotnetapp.Models
{
    public class Vehicle
    {
        public int VehicleId { get; set; }
        public string Model { get; set; }
        public string Type { get; set; }
        public decimal RentalPrice { get; set; }
        public int BranchId { get; set; }
    }
}