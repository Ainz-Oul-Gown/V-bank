using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace V_bank.Zaem
{
    internal class ZaemData
    {
        public int ZaemId { get; set; }
        public DateTime ZaemDate { get; set; }
        public decimal ZaemSumma { get; set; }
        public string Descriptions { get; set; }
        public string Status { get; set; }
        public int ClientId { get; set; }
        public decimal SummaOst { get; set; }
    }
}
