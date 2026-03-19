using PracticaTecnica.Models;
using System.Globalization;
using System.Text.RegularExpressions;

namespace PracticaTecnica.Services
{
    public class TransactionValidationService
    {
        private const String AcceptedServiceState = "Accepted";
        private const String RejectedServiceState = "Rejected";
        private const String DateFormat = "yyyy-MM-dd";
        private HashSet<Int32> fIds = new HashSet<Int32>();
        private HashSet<Int32> fSequences = new HashSet<Int32>();
        public Boolean Validate(String[] fields, Int32 rowNumber, out CashMovement cashMovement, out String message)
        {
            cashMovement = null;
            message = String.Empty;

            if (!ValidateId(fields[0], ref message, out Int32 id)) return false;
            if (!ValidateSequence(fields[1], ref message, out Int32 sequence)) return false;
            if (!ValidateServiceName(fields[2], ref message)) return false;
            if (!ValidateServiceState(fields[3], ref message)) return false;
            if (!ValidateCashValue(fields[4], ref message, out Decimal value)) return false;
            if (!ValidateTeller(fields[5], ref message)) return false;
            if (!ValidateDate(fields[6], ref message, out DateTime date)) return false;
            if (!ValidateBusinessRule(fields[3], value, ref message)) return false;

            cashMovement = new CashMovement()
            {
                Id = id,
                Sequence = sequence,
                ServiceName = fields[2],
                ServiceState = fields[3],
                CashValue = value,
                TellerId = fields[5],
                DateSettlement = date
            };          

            return true;
        }

        private Boolean ValidateId(String value, ref String message, out Int32 id)
        {
            if (!Int32.TryParse(value, out id))
            {
                message = $"Id inválido. ACTUAL => {value}";
                return false;
            }

            if (fIds.Contains(id))
            {
                message = "Id duplicado";
                return false;
            }
            fIds.Add(id);
            return true;
        }

        private Boolean ValidateSequence(String value, ref String message, out Int32 sequence)
        {
            if (!Int32.TryParse(value, out sequence))
            {
                message = $"Secuencia inválida. ACTUAL => {sequence}";
                return false;
            }

            if (fSequences.Contains(sequence))
            {
                message = $"Secuencia duplicada. ACTUAL => {sequence}";
                return false;
            }
            fSequences.Add(sequence);
            return true;
        }

        private Boolean ValidateServiceName(String value, ref String message)
        {
            if (String.IsNullOrWhiteSpace(value))
            {
                message = "ServiceName vacío";
                return false;
            }
            return true;
        }

        private Boolean ValidateServiceState(String state, ref String message)
        {
            if (state != AcceptedServiceState && state != RejectedServiceState)
            {
                message = $"ServiceState inválido. ACTUAL => {state}";
                return false;
            }
            return true;
        }

        private Boolean ValidateCashValue(String value, ref String message, out Decimal amount)
        {

            if (!Decimal.TryParse(value, out amount) || value.Contains("."))
            {
                message = $"CashValue inválido. ACTUAL => {amount}";
                return false;
            }

            amount = amount / 100m;

            if (amount < 0)
            {
                message = $"CashValue negativo. ACTUAL => {amount}";
                return false;
            }

            return true;
        }

        private Boolean ValidateTeller(String value, ref String message)
        {
            if (!Regex.IsMatch(value, @"^\d{3}$"))
            {
                message = $"TellerId inválido. Debe tener exactamente 3 caracteres. ACTUAL => {value}";
                return false;
            }
            return true;
        }

        private Boolean ValidateDate(String value, ref String message, out DateTime date)
        {
            if (!DateTime.TryParseExact(value, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
            {
                message = $"Fecha inválida. ACTUAL => {date}";
                return false;
            }
            return true;
        }

        private Boolean ValidateBusinessRule(String state, Decimal value, ref String message)
        {
            if (state == RejectedServiceState && value != 0)
            {
                message = $"ServiceState rechazado, CashValue debe ser 0. => ACTUAL = {(value / 100):N2}";
                return false;
            }
            return true;
        }
    }
}