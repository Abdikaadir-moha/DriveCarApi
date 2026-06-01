using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DriveCarSolutionApi.Models
{
    public class Vehicles
    {
        [Key]
        public int Id { get; set; }

        public string CarName { get; set; }

        public string Model { get; set; }

        public int Year { get; set; }

        // Foreign key for Customers
        public int CustomerId { get; set; }

        [ForeignKey("CustomerId")]
        public Customers? Customer { get; set; }

        // Navigation property for related services
        public ICollection<VehicleServices>? VehicleServices { get; set; } = new List<VehicleServices>();
    }
}
