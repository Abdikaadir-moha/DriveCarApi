using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DriveCarSolutionApi.Models
{
    public class Customers
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        // Navigation property for related vehicles
        public ICollection<Vehicles> Vehicles { get; set; } = new List<Vehicles>();
    }
}
