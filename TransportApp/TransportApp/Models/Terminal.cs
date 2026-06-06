using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TransportApp.Models
{
    [Table("terminals")]
    public class Terminal
    {
        public int id { get; set; }
        public string name { get; set; } = null!;
        public List<Cargo> Cargos { get; set; } = new();
    }
}
