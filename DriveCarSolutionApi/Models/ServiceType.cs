using System.ComponentModel.DataAnnotations;

namespace DriveCarSolutionApi.Models
{
    public class ServiceType
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        // Navigation property for related vehicle services
        public ICollection<VehicleServices> VehicleServices { get; set; } = new List<VehicleServices>();
    }
}
