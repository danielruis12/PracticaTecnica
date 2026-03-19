using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaTecnica.Models
{
    /// <summary>
    /// Resultado del procesamiento de un archivo de movimientos de caja
    /// </summary>
    public class ProcessingSummary
    {
        public Int32 TotalRecords { get; set; }
        public Int32 AcceptedRecords { get; set; }
        public Int32 RejectedRecords { get; set; }
        public Decimal TotalGeneral { get; set; }
        public String RejectionFileName { get; set; }
        public Dictionary<String, Decimal>CashAmountByDate { get; set; }
        public Dictionary<String, Object> Cajero { get; set; }
    }
}
