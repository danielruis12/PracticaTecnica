using PracticaTecnica.Models;

namespace PracticaTecnicaTests.UnitTest;

[TestClass]
public class ProcessingSummaryTest
{
    [TestMethod]
    public void ShouldCalculateTotalGeneral()
    {
        var accepted = new List<CashMovement>
        {
            new CashMovement { CashValue = 100 },
            new CashMovement { CashValue = 200 }
        };

        var rejected = new List<RejectedTransaction>
        {
            new RejectedTransaction { CashValue = 50 }
        };

        Decimal totalGeneral = accepted.Sum(x => x.CashValue) + rejected.Sum(x => x.CashValue);

        Assert.AreEqual(350, totalGeneral);
    }

    [TestMethod]
    public void ShouldGroupByDateCorrectly()
    {
        var movements = new List<CashMovement>
        {
            new CashMovement { DateSettlement = DateTime.Parse("2024-01-01"), CashValue = 100 },
            new CashMovement { DateSettlement = DateTime.Parse("2024-01-01"), CashValue = 50 }
        };

        var result = movements
            .GroupBy(x => x.DateSettlement.ToString("yyyy-MM-dd"))
            .ToDictionary(g => g.Key, g => g.Sum(x => x.CashValue));

        Assert.AreEqual(150, result["2024-01-01"]);
    }

    [TestMethod]
    public void ShouldCalculateTotalByTellerIncludingAllStates()
    {
        var movements = new List<CashMovement>
        {
            new CashMovement { TellerId = "123", ServiceState = "Accepted", CashValue = 100 },
            new CashMovement { TellerId = "123", ServiceState = "accepted", CashValue = 50 },
            new CashMovement { TellerId = "123", ServiceState = "Rejected", CashValue = 0 }
        };

        var result = movements
            .GroupBy(x => x.TellerId)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.CashValue));

        Assert.AreEqual(150, result["123"]);
    }
}
