using System.Text;
using System.Text.Json;

namespace SalesReport;

class Program
{
    static void Main()
    {
        string storesPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "stores");
        if (!Directory.Exists(storesPath)) CreateSampleData(storesPath);
        GenerateSalesSummaryReport(storesPath);
        Console.WriteLine("Report generated: SalesSummary.txt");
        Console.ReadKey();
    }

    static void GenerateSalesSummaryReport(string storesDirectory)
    {
        string[] salesFiles = Directory.GetFiles(storesDirectory, "*.json");
        var storeTotals = new Dictionary<string, decimal>();
        decimal grandTotal = 0m;

        foreach (string filePath in salesFiles)
        {
            string jsonContent = File.ReadAllText(filePath);
            using JsonDocument doc = JsonDocument.Parse(jsonContent);
            decimal fileTotal = 0m;

            // If the file contains an array of sales objects
            if (doc.RootElement.ValueKind == JsonValueKind.Array)
            {
                foreach (JsonElement sale in doc.RootElement.EnumerateArray())
                {
                    // Try "Amount" first, then "Price"
                    if (sale.TryGetProperty("Amount", out JsonElement amount))
                        fileTotal += amount.GetDecimal();
                    else if (sale.TryGetProperty("Price", out JsonElement price))
                        fileTotal += price.GetDecimal();
                }
            }
            // If the file contains a single object with a "Total" property
            else if (doc.RootElement.TryGetProperty("Total", out JsonElement totalProp))
            {
                fileTotal = totalProp.GetDecimal();
            }
            // If it's a single object with "Amount" or "Price"
            else if (doc.RootElement.TryGetProperty("Amount", out JsonElement singleAmount))
            {
                fileTotal = singleAmount.GetDecimal();
            }
            else if (doc.RootElement.TryGetProperty("Price", out JsonElement singlePrice))
            {
                fileTotal = singlePrice.GetDecimal();
            }

            storeTotals[Path.GetFileName(filePath)] = fileTotal;
            grandTotal += fileTotal;
        }

        StringBuilder report = new StringBuilder();
        report.AppendLine("Sales Summary");
        report.AppendLine("----------------------------");
        report.AppendLine($" Total Sales: {grandTotal.ToString("C")}");
        report.AppendLine();
        report.AppendLine(" Details:");
        foreach (var kvp in storeTotals)
            report.AppendLine($"  {kvp.Key}: {kvp.Value.ToString("C")}");

        string reportPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SalesSummary.txt");
        File.WriteAllText(reportPath, report.ToString());
        Console.WriteLine(report.ToString());
    }

    static void CreateSampleData(string storesPath)
    {
        Directory.CreateDirectory(storesPath);
        var store1 = new[] { new { Amount = 1250.50m }, new { Amount = 815.75m }, new { Amount = 430.00m } };
        File.WriteAllText(Path.Combine(storesPath, "store1.json"), JsonSerializer.Serialize(store1));
        var store2 = new { Total = 3240.99m };
        File.WriteAllText(Path.Combine(storesPath, "store2.json"), JsonSerializer.Serialize(store2));
        var store3 = new[] { new { Price = 560.25m }, new { Price = 990.00m } };
        File.WriteAllText(Path.Combine(storesPath, "store3.json"), JsonSerializer.Serialize(store3));
    }
}