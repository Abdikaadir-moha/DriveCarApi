using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DriveCarSolutionApi.Models
{
    public class VehicleServices
    {
        [Key]
        public int Id { get; set; }

        public DateTime ServiceDate { get; set; }

        public decimal Cost { get; set; }

        // Foreign key for Vehicles
        public int VehicleId { get; set; }

        [ForeignKey("VehicleId")]
        public Vehicles? Vehicle { get; set; }

        // Foreign key for ServiceType
        public int ServiceTypeId { get; set; }

        [ForeignKey("ServiceTypeId")]
        public ServiceType? ServiceType { get; set; }
    }
}
