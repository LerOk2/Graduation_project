using System.ComponentModel.DataAnnotations.Schema;

namespace TransportApp.Models
{
    [Table("counterparties")]
    public class Counterparty
    {
        public int id { get; set; }
        public string type { get; set; } = null!;
        public string? fullname { get; set; }
        public string? passportnumber { get; set; }
        public string? passportissuedby { get; set; }
        public DateOnly? passportissueddate { get; set; }
        public DateOnly? birthdate { get; set; }
        public string? organizationname { get; set; }
        public string? unp { get; set; }
        public string? legaladdress { get; set; }
        public string? contactperson { get; set; }
        public string? contractnumber { get; set; }
        public string phone { get; set; } = null!;
        public string email { get; set; } = null!;
        public string? regestration_adress { get;set; } = null!;

        [NotMapped]
        public string DisplayName => type == "Физ" ? fullname : organizationname;
        public Counterparty Clone()
        {
            return (Counterparty)this.MemberwiseClone();
            // Для глубокого клонирования — копируй вручную все свойства
        }
    }

}