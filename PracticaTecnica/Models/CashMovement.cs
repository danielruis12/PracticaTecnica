using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaTecnica.Models
{
    /// <summary>
    /// Esta clase representa un movimiento de caja validado
    /// </summary>
    public class CashMovement
    {
        public Int32 Id { get; set; }
        public Int32 Sequence { get; set; }
        public String ServiceName { get; set; }
        public String ServiceState {get; set; }
        public Decimal CashValue { get; set; }
        public String TellerId { get; set; }
        public DateTime DateSettlement { get; set; }
        public Int32 OriginalRowNumber { get; set; }
    }
}
