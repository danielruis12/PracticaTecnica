using PracticaTecnica.Services;

namespace PracticaTecnicaTests.UnitTest;

[TestClass]
public class FileProcessingServiceTest
{
    [TestMethod]
    public void Process_ShouldGenerateSummaryFile()
    {
        String filePath = "testfile.txt";

        File.WriteAllLines(filePath, new[]
        {
        "RowNumber|Sequence|ServiceName|ServiceState|CashValue|TellerId|DateSettlement",
        "1|0001|PagoServicio|Accepted|1000,50|101|2024-03-15"
    });

        FileProcessingService service = new FileProcessingService();
        service.Process(filePath);

        Boolean exists = File.Exists("resumentestfile.txt");

        Assert.IsTrue(exists);
    }

    [TestMethod]
    public void Process_ShouldGenerateRejectionFile_WhenInvalid()
    {
        String filePath = "testfile2.txt";

        File.WriteAllLines(filePath, new[]
        {
        "RowNumber|Sequence|ServiceName|ServiceState|CashValue|TellerId|DateSettlement",
        "ABC|0001|PagoServicio|Accepted|1000,50|101|2024-03-15"
    });

        FileProcessingService service = new FileProcessingService();
        service.Process(filePath);

        Boolean exists = File.Exists("rechazostestfile2.txt");

        Assert.IsTrue(exists);
    }

    [TestMethod]
    public void Process_ShouldGroupByTeller()
    {
        String filePath = "testfile3.txt";

        File.WriteAllLines(filePath, new[]
        {
        "RowNumber|Sequence|ServiceName|ServiceState|CashValue|TellerId|DateSettlement",
        "1|0001|PagoServicio|Accepted|100,00|101|2024-03-15",
        "2|0002|PagoServicio|Rejected|0,00|101|2024-03-15"
    });

        FileProcessingService service = new FileProcessingService();
        service.Process(filePath);

        String json = File.ReadAllText("resumentestfile3.txt");

        Assert.IsTrue(json.Contains("101"));
    }
}
