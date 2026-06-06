using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TransportApp.Models
{
    [Table("transports")]
    public class Transport
    {
        public int id { get; set; }
        public string markingid { get; set; } = null!;
        public int senderid { get; set; }
        public int departureterminalid { get; set; }
        public string description { get; set; } = null!;
        public int receiverid { get; set; }
        public int destinationterminalid { get; set; }
        public double weight { get; set; }
        public double volume { get; set; }
        public int? packagingid { get; set; }
        public int? insuranceid { get; set; }
        public decimal cost { get; set; }
        public int? carid { get; set; }         // Добавлено
        public int? driverid { get; set; }       // Добавлено
        public Counterparty Sender { get; set; } = null!;
        public Counterparty Receiver { get; set; } = null!;
        public Terminal DepartureTerminal { get; set; } = null!;
        public Terminal DestinationTerminal { get; set; } = null!;
        public Packaging? Packaging { get; set; }
        public Insurance? Insurance { get; set; }
        public Car Car { get; set; } = null!;   // Навигационное свойство для Car
        public Driver Driver { get; set; } = null!; // Навигационное свойство для Driver

        public virtual ICollection<Cargo> Cargos { get; set; } = new List<Cargo>();
    }
}
