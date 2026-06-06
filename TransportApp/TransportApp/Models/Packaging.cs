using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TransportApp.Models
{
    [Table("packagings")]
    public class Packaging
    {
        public int id { get; set; }
        public string name { get; set; } = null!;
        public decimal price { get; set; }
    }
}
