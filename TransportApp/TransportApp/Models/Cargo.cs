using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TransportApp.Models
{
    [Table("cargos")]
    public class Cargo
    {
        public int id { get; set; }
        public string markingid { get; set; } = null!; // номер маркировки]
        public double? weight { get; set; }            // масса
        public double? places { get; set; }               // количество мест
        public string? notes { get; set; }            // примечания
        public string status { get; set; }  // по умолчанию
        public string payment_status { get; set; } = "Не оплачено";
        public int terminalid { get; set; }
        public int? transportid { get; set; }
        public int? waybillid { get; set; }
        public Terminal Terminal { get; set; } = null!;
    }
    [Table("cars")]
    public class Car
    {
        public int id { get; set; }
        public string name { get; set; } = null!;
        public double capacity { get; set; }
        public double? value { get; set; }
        public virtual ICollection<CarDriverAssignment> CarDriverAssignments { get; set; } = new List<CarDriverAssignment>();
    }

    [Table("drivers")]
    public class Driver
    {
        public int id { get; set; }
        public string name { get; set; } = null!;
    }
    

}
