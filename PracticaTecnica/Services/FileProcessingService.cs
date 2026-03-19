using PracticaTecnica.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace PracticaTecnica.Services
{
    public class FileProcessingService
    {
        private const Char FieldSeparator = '|';
        private const String RejectionHeader = "Numero de la fila original|Mensaje de Error o de validación fallida";
        private const String RejectionPrefix = "rechazos";
        private const String SummaryPrefix = "resumen";
        private TransactionValidationService fValidator = new TransactionValidationService();

        public void Process(String filePath)
        {
            List<CashMovement> accepted = new List<CashMovement>();
            List<RejectedTransaction> rejected = new List<RejectedTransaction>();
            Int32 rowNumber = 0;

            foreach (String line in File.ReadLines(filePath).Skip(1))
            {
                rowNumber++;
                String[] fields = line.Split(FieldSeparator);
                Boolean isValid = fValidator.Validate(fields, rowNumber, out CashMovement movement, out String message);

                if (isValid)
                {
                    accepted.Add(movement);
                } else
                {
                    Decimal.TryParse(fields[4], NumberStyles.Number, new CultureInfo("es-CO"), out Decimal rawValue);
                    rejected.Add(new RejectedTransaction
                    {
                        RowNumber = rowNumber,
                        ValidationMessage = message,
                        TellerId = fields[5],
                        ServiceState = fields[3],
                        CashValue = rawValue
                    });
                }
            }

            GenerateReports(filePath, accepted, rejected);
        }

        private void GenerateReports (String filePath, List<CashMovement> accepted, List<RejectedTransaction> rejected)
        {
            String baseName = Path.GetFileName(filePath);
            Decimal totalAccepted = accepted.Sum(x => x.CashValue);
            Decimal totalRejected = rejected.Sum(x => x.CashValue);
            Decimal totalGeneral = totalAccepted + totalRejected;

            if (rejected.Any())
            {
                List<String>lines = new List<String> { RejectionHeader };
                lines.AddRange(rejected.Select(x => $"{x.RowNumber} | {x.ValidationMessage}"));
                File.WriteAllLines(RejectionPrefix + baseName, lines);
            }

            var allMovements = accepted.Select(x => new { x.TellerId, x.ServiceState, x.CashValue }).Concat(rejected.Select(x => new { x.TellerId, x.ServiceState, x.CashValue }));
            ProcessingSummary summary = new ProcessingSummary()
            {
                TotalRecords = accepted.Count + rejected.Count,
                AcceptedRecords = accepted.Count,
                RejectedRecords = rejected.Count,
                RejectionFileName = rejected.Any() ? RejectionPrefix + baseName : "",
                CashAmountByDate = accepted.GroupBy(x => x.DateSettlement.ToString("yyyy-MM-dd")).ToDictionary(g => g.Key, g => g.Sum(x => x.CashValue)),
                Cajero = allMovements
                .GroupBy(x => x.TellerId)
                .ToDictionary(
                    g => g.Key, 
                    g => (Object)new 
                    { 
                        Total = g.Sum(x => x.CashValue), 
                        ByState = g.GroupBy(s => s.ServiceState)
                        .ToDictionary(
                            s => s.Key, 
                            s => s.Sum(x => x.CashValue)
                            )
                    }
                ),
            };

            String json = JsonSerializer.Serialize(summary, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(SummaryPrefix + baseName, json);
        }
    }
}
