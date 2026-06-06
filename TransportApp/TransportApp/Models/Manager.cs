using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace TransportApp.Models
{
        [Table("work_acts")]
        public class WorkAct
        {
            public int id { get; set; }
            public int transportid { get; set; }
            public int counterpartyid { get; set; } // Юр. лицо
            public string actnumber { get; set; } = null!;
            public DateOnly actdate { get; set; }
            public decimal amount { get; set; }
            public Transport Transport { get; set; } = null!;
            public Counterparty Counterparty { get; set; } = null!;
        }

        [Table("transfer_acts")]
        public class TransferAct
        {
            public int id { get; set; }
            public int transportid { get; set; }
            public int counterpartyid { get; set; } // Физ. лицо
            public string actnumber { get; set; } = null!;
            public DateOnly actdate { get; set; }
            public Transport Transport { get; set; } = null!;
            public Counterparty Counterparty { get; set; } = null!;
        }

        [Table("contracts")]
        public class Contract
        {
            public int id { get; set; }
            public int counterpartyid { get; set; } // Юр. лицо
            public string contractnumber { get; set; } = null!;
            public DateOnly contractdate { get; set; }
            public string description { get; set; } = null!;
            public Counterparty Counterparty { get; set; } = null!;
       
    }
}
