using System.ComponentModel.DataAnnotations.Schema;

namespace TransportApp.Models
{
    [Table("car_driver_assignments")]
    public class CarDriverAssignment
    {
        public int id { get; set; }
        public int carid { get; set; }
        public virtual Car Car { get; set; } = null!;
        public int driverid { get; set; }
        public virtual Driver Driver { get; set; } = null!;
        public string route { get; set; } = string.Empty;
        public string schedule { get; set; } = string.Empty;
    }
}