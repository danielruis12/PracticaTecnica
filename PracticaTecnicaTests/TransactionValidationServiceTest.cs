using PracticaTecnica.Models;
using PracticaTecnica.Services;

namespace PracticaTecnicaTests
{
    [TestClass]
    public sealed class TransactionValidationServiceTest
    {
        private TransactionValidationService fService;

        [TestInitialize]
        public void Setup()
        {
            fService = new TransactionValidationService();
        }

        [TestMethod]
        public void Validate_ShouldReturnTrue_WhenValidInput()
        {
            String[] fields = new[]
            {
            "1", "100", "PagoServicio", "Accepted", "100,50", "123", "2024-01-01"
        };

            Boolean result = fService.Validate(fields, 1, out CashMovement movement, out String message);

            Assert.IsTrue(result);
            Assert.IsNotNull(movement);
        }

        [TestMethod]
        public void Validate_ShouldFail_WhenIdIsNotNumeric()
        {
            String[] fields = new[]
            {
            "ABC", "100", "Pago", "Accepted", "100,50", "123", "2024-01-01"
        };

            Boolean result = fService.Validate(fields, 1, out _, out _);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Validate_ShouldFail_WhenCashValueHasDot()
        {
            String[] fields = new[]
            {
            "1", "100", "Pago", "Accepted", "100.50", "123", "2024-01-01"
        };

            Boolean result = fService.Validate(fields, 1, out _, out _);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Validate_ShouldFail_WhenServiceStateInvalid()
        {
            String[] fields = new[]
            {
            "1", "100", "Pago", "accepted", "100,50", "123", "2024-01-01"
        };

            Boolean result = fService.Validate(fields, 1, out _, out _);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Validate_ShouldFail_WhenTellerIdNotThreeDigits()
        {
            String[] fields = new[]
            {
            "1", "100", "Pago", "Accepted", "100,50", "12", "2024-01-01"
        };

            Boolean result = fService.Validate(fields, 1, out _, out _);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Validate_ShouldFail_WhenDateInvalidFormat()
        {
            String[] fields = new[]
            {
            "1", "100", "Pago", "Accepted", "100,50", "123", "01-01-2024"
        };

            Boolean result = fService.Validate(fields, 1, out _, out _);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Validate_ShouldFail_WhenDuplicateId()
        {
            String[] fields1 = { "1", "100", "Pago", "Accepted", "100,00", "123", "2024-01-01" };
            String[] fields2 = { "1", "101", "Pago", "Accepted", "200,00", "123", "2024-01-01" };

            fService.Validate(fields1, 1, out _, out _);
            Boolean result = fService.Validate(fields2, 2, out _, out _);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Validate_ShouldFail_WhenRejectedHasValueGreaterThanZero()
        {
            String[] fields = new[]
            {
            "2", "200", "Pago", "Rejected", "100,00", "123", "2024-01-01"
        };

            Boolean result = fService.Validate(fields, 1, out _, out _);

            Assert.IsFalse(result);
        }
    }
}
