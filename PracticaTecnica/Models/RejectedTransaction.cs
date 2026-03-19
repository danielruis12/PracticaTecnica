using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaTecnica.Models
{
    /// <summary>
    /// Registro rechazado durante la validación
    /// </summary>
    public class RejectedTransaction
    {
        public Int32 RowNumber { get; set; }
        public String ValidationMessage { get; set; }
        public String TellerId { get; set; }
        public String ServiceState { get; set; }
        public Decimal CashValue { get; set; }

    }
}
