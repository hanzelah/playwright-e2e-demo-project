// =============================================================================
// FILE: TablePage.cs
// PURPOSE: Page Object Model for EPEX SPOT Market Results table
// AUTHOR: Muhd Hanzelah Zameer Khan
// =============================================================================
// This Page Object encapsulates all interactions with the EPEX SPOT table.
// It extracts Low, High, Last, and Weight Average price columns and
// exports the data to a CSV file.
// =============================================================================

using Microsoft.Playwright;

namespace PlaywrightDemo.Pages;

/// <summary>
/// Page Object Model for the EPEX SPOT Market Results page.
/// Handles table data extraction and CSV export.
/// </summary>
public class TablePage : BasePage
{
    // =========================================================================
    // SELECTORS - CSS selectors for table elements
    // =========================================================================
    
    /// <summary>Selector for table rows</summary>
    private const string TABLE_ROW_SELECTOR = "table tbody tr";
    
    /// <summary>Selector for Low price column (£/MWh)</summary>
    private const string LOW_COLUMN_SELECTOR = "tr[class^='child-'].active td:nth-child(1)";
    
    /// <summary>Selector for High price column (£/MWh)</summary>
    private const string HIGH_COLUMN_SELECTOR = "tr[class^='child-'].active td:nth-child(2)";
    
    /// <summary>Selector for Last price column (£/MWh)</summary>
    private const string LAST_COLUMN_SELECTOR = "tr[class^='child-'].active td:nth-child(3)";
    
    /// <summary>Selector for Weight Average price column (£/MWh)</summary>
    private const string WEIGHTAVERAGE_COLUMN_SELECTOR = "tr[class^='child-'].active td:nth-child(4)";

    /// <summary>
    /// Creates a new TablePage instance.
    /// </summary>
    /// <param name="page">The Playwright IPage instance</param>
    public TablePage(IPage page) : base(page)
    {
    }

    /// <summary>
    /// Waits for table rows to be visible on the page.
    /// </summary>
    /// <param name="timeoutMs">Timeout in milliseconds</param>
    public async Task WaitForTableRowsAsync(int timeoutMs = 30000)
    {
        var locator = _page.Locator(TABLE_ROW_SELECTOR);
        await locator.First.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = timeoutMs
        });
    }

    /// <summary>
    /// Gets the number of table rows on the page.
    /// </summary>
    /// <returns>Count of table rows</returns>
    public async Task<int> GetTableRowCountAsync()
    {
        var locator = _page.Locator(TABLE_ROW_SELECTOR);
        return await locator.CountAsync();
    }

    /// <summary>
    /// Gets all values from the Low price column.
    /// </summary>
    /// <returns>List of Low price values</returns>
    public async Task<List<string>> GetLowColumnValuesAsync()
    {
        return await GetColumnValuesAsync(LOW_COLUMN_SELECTOR);
    }

    /// <summary>
    /// Gets all values from the High price column.
    /// </summary>
    /// <returns>List of High price values</returns>
    public async Task<List<string>> GetHighColumnValuesAsync()
    {
        return await GetColumnValuesAsync(HIGH_COLUMN_SELECTOR);
    }

    /// <summary>
    /// Gets all values from the Last price column.
    /// </summary>
    /// <returns>List of Last price values</returns>
    public async Task<List<string>> GetLastColumnValuesAsync()
    {
        return await GetColumnValuesAsync(LAST_COLUMN_SELECTOR);
    }

    /// <summary>
    /// Gets all values from the Weight Average price column.
    /// </summary>
    /// <returns>List of Weight Average price values</returns>
    public async Task<List<string>> GetWeightAverageColumnValuesAsync()
    {
        return await GetColumnValuesAsync(WEIGHTAVERAGE_COLUMN_SELECTOR);
    }

    /// <summary>
    /// Gets all values from all 4 price columns.
    /// </summary>
    /// <returns>Dictionary with column names and their values</returns>
    public async Task<Dictionary<string, List<string>>> GetAllColumnValuesAsync()
    {
        return new Dictionary<string, List<string>>
        {
            { "Low", await GetLowColumnValuesAsync() },
            { "High", await GetHighColumnValuesAsync() },
            { "Last", await GetLastColumnValuesAsync() },
            { "WeightAverage", await GetWeightAverageColumnValuesAsync() }
        };
    }

    /// <summary>
    /// Exports the extracted price data to a CSV file.
    /// Columns: Low (£/MWh), High (£/MWh), Last (£/MWh), Weight Avg. (£/MWh)
    /// </summary>
    /// <param name="filePath">Path to save the CSV file</param>
    /// <param name="lowValues">Low price values</param>
    /// <param name="highValues">High price values</param>
    /// <param name="lastValues">Last price values</param>
    /// <param name="weightAvgValues">Weight Average price values</param>
    public void ExportToCsv(
        string filePath,
        List<string> lowValues,
        List<string> highValues,
        List<string> lastValues,
        List<string> weightAvgValues)
    {
        // Create output directory if it doesn't exist
        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // Write CSV file
        using var writer = new StreamWriter(filePath);
        
        // Write header row with column names as specified
        writer.WriteLine("Low (£/MWh),High (£/MWh),Last (£/MWh),Weight Avg. (£/MWh)");
        
        // Write data rows
        var rowCount = Math.Max(
            Math.Max(lowValues.Count, highValues.Count),
            Math.Max(lastValues.Count, weightAvgValues.Count));
        
        for (int i = 0; i < rowCount; i++)
        {
            var low = i < lowValues.Count ? EscapeCsvValue(lowValues[i]) : "";
            var high = i < highValues.Count ? EscapeCsvValue(highValues[i]) : "";
            var last = i < lastValues.Count ? EscapeCsvValue(lastValues[i]) : "";
            var weightAvg = i < weightAvgValues.Count ? EscapeCsvValue(weightAvgValues[i]) : "";
            
            writer.WriteLine($"{low},{high},{last},{weightAvg}");
        }
    }

    /// <summary>
    /// Generates a timestamped CSV file path.
    /// </summary>
    /// <param name="directory">Output directory</param>
    /// <param name="prefix">File name prefix</param>
    /// <returns>Full file path with timestamp</returns>
    public string GenerateCsvFilePath(string directory, string prefix = "MarketData")
    {
        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        return Path.Combine(directory, $"{prefix}_{timestamp}.csv");
    }

    /// <summary>
    /// Gets all text values from elements matching the selector.
    /// </summary>
    private async Task<List<string>> GetColumnValuesAsync(string selector)
    {
        var values = new List<string>();
        var locator = _page.Locator(selector);
        var count = await locator.CountAsync();

        for (int i = 0; i < count; i++)
        {
            var text = await locator.Nth(i).TextContentAsync();
            values.Add(text?.Trim() ?? string.Empty);
        }

        return values;
    }

    /// <summary>
    /// Escapes a value for CSV format (handles commas and quotes).
    /// </summary>
    private string EscapeCsvValue(string value)
    {
        if (string.IsNullOrEmpty(value))
            return "";
        
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
        {
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }
        
        return value;
    }
}
