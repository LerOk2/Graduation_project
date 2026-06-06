using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace TransportApp.Models
{
    [Table("waybills")]
    public class Waybill
    {
        public int id { get; set; }
        public string markingid { get; set; } = null!; // Идентификаторы маркировок грузов (через запятую, например, "M123,M456")
        public string waybillnumber { get; set; } = null!; // Номер маршрутного листа
        public int carid { get; set; } // ID машины
        public Car Car { get; set; } = null!; // Навигационное свойство для машины
        public int driverid { get; set; } // ID водителя
        public Driver Driver { get; set; } = null!; // Навигационное свойство для водителя
        public DateOnly departuredate { get; set; } // Дата отправки
        public DateOnly arrivaldate { get; set; } // Дата прибытия
        public string? notes { get; set; } // Примечания

        public virtual ICollection<Cargo> Cargos { get; set; } = new List<Cargo>();
    }
}