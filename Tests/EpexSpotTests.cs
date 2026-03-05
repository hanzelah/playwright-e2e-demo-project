// =============================================================================
// FILE: EpexSpotTests.cs
// PURPOSE: Scrape EPEX SPOT market data and export to CSV
// AUTHOR: Muhd Hanzelah Zameer Khan
// =============================================================================
// This test performs the following:
// 1. Opens Chrome browser at 1920x1080 resolution
// 2. Navigates to EPEX SPOT Market Results page
// 3. Waits for the data table to load
// 4. Extracts Low, High, Last, and Weight Average price columns
// 5. Exports the scraped data to a CSV file
// =============================================================================

using Microsoft.Playwright;
using NUnit.Framework;
using PlaywrightDemo.Configuration;
using PlaywrightDemo.Pages;

namespace PlaywrightDemo.Tests;

/// <summary>
/// Test class for scraping EPEX SPOT market data.
/// Uses Playwright for browser automation and Page Object Model pattern.
/// </summary>
[TestFixture]
[Description("EPEX SPOT Market Data Scraper - TestDome Assignment")]
public class EpexSpotTests
{
    private IPlaywright _playwright = null!;
    private IBrowser _browser = null!;
    private IBrowserContext _context = null!;
    private IPage _page = null!;

    /// <summary>
    /// One-time setup: Initialize Playwright and launch the browser.
    /// </summary>
    [OneTimeSetUp]
    public async Task OneTimeSetup()
    {
        // Create Playwright instance
        _playwright = await Playwright.CreateAsync();
        
        // Get the configured browser type (Chromium/Firefox/WebKit)
        var browserType = GetBrowserType();
        
        // Log browser configuration
        TestContext.WriteLine($"Browser: {BrowserSettings.BROWSER_TYPE}");
        TestContext.WriteLine($"Headless: {BrowserSettings.HEADLESS}");
        TestContext.WriteLine($"Viewport: {BrowserSettings.VIEWPORT_WIDTH}x{BrowserSettings.VIEWPORT_HEIGHT}");
        
        // Launch the browser
        _browser = await browserType.LaunchAsync(BrowserSettings.GetLaunchOptions());
    }

    /// <summary>
    /// Setup before each test: Create a fresh browser context and page.
    /// </summary>
    [SetUp]
    public async Task Setup()
    {
        // Create new browser context with configured viewport
        _context = await _browser.NewContextAsync(BrowserSettings.GetContextOptions());
        
        // Create new page (browser tab)
        _page = await _context.NewPageAsync();
        
        // Set default timeout for page operations
        _page.SetDefaultTimeout(BrowserSettings.DEFAULT_TIMEOUT_MS);
        
        TestContext.WriteLine($"\n--- Starting test: {TestContext.CurrentContext.Test.Name} ---");
    }

    /// <summary>
    /// Cleanup after each test: Close the page and context.
    /// </summary>
    [TearDown]
    public async Task TearDown()
    {
        TestContext.WriteLine($"--- Completed test: {TestContext.CurrentContext.Test.Name} ---\n");
        
        if (_page != null)
            await _page.CloseAsync();
        
        if (_context != null)
            await _context.CloseAsync();
    }

    /// <summary>
    /// One-time cleanup: Close the browser and dispose Playwright.
    /// </summary>
    [OneTimeTearDown]
    public async Task OneTimeTearDown()
    {
        if (_browser != null)
            await _browser.CloseAsync();
        
        _playwright?.Dispose();
    }

    /// <summary>
    /// Main Test: Scrapes EPEX SPOT market data and exports to CSV.
    /// 
    /// Steps:
    /// 1. Navigate to EPEX SPOT Market Results page
    /// 2. Wait for data table to load
    /// 3. Extract Low, High, Last, Weight Average columns
    /// 4. Export data to CSV file
    /// </summary>
    [Test]
    [Description("Scrapes Low, High, Last, Weight Average prices from EPEX SPOT and exports to CSV")]
    public async Task ScrapeMarketData_AndExportToCsv()
    {
        // Step 1: Create Page Object (POM pattern)
        var tablePage = new TablePage(_page);

        // Step 2: Navigate to EPEX SPOT Market Results page
        TestContext.WriteLine($"Navigating to: {BrowserSettings.TARGET_URL}");
        await tablePage.NavigateToAsync(BrowserSettings.TARGET_URL);
        TestContext.WriteLine($"Page loaded: {tablePage.CurrentUrl}");

        // Step 3: Log page title
        var pageTitle = await tablePage.GetTitleAsync();
        TestContext.WriteLine($"Page title: {pageTitle}");

        // Step 4: Wait for table rows to be visible
        TestContext.WriteLine("Waiting for table data to load...");
        await tablePage.WaitForTableRowsAsync(BrowserSettings.DEFAULT_TIMEOUT_MS);
        TestContext.WriteLine("Table data loaded successfully");

        // Step 5: Count table rows
        var rowCount = await tablePage.GetTableRowCountAsync();
        TestContext.WriteLine($"Found {rowCount} table rows");
        Assert.That(rowCount, Is.GreaterThan(0), "Should find at least one table row");

        // Step 6: Extract values from all 4 price columns
        TestContext.WriteLine("\nExtracting price data from columns...");
        var allColumnValues = await tablePage.GetAllColumnValuesAsync();
        
        var lowValues = allColumnValues["Low"];
        var highValues = allColumnValues["High"];
        var lastValues = allColumnValues["Last"];
        var weightAvgValues = allColumnValues["WeightAverage"];

        // Step 7: Display extraction summary
        TestContext.WriteLine($"\nExtracted Data Summary:");
        TestContext.WriteLine($"  Low (£/MWh): {lowValues.Count} values");
        TestContext.WriteLine($"  High (£/MWh): {highValues.Count} values");
        TestContext.WriteLine($"  Last (£/MWh): {lastValues.Count} values");
        TestContext.WriteLine($"  Weight Avg. (£/MWh): {weightAvgValues.Count} values");

        // Display sample data (first 5 rows)
        TestContext.WriteLine($"\nSample Data (first 5 rows):");
        var sampleCount = Math.Min(5, lowValues.Count);
        for (int i = 0; i < sampleCount; i++)
        {
            TestContext.WriteLine($"  Row {i + 1}: Low={lowValues[i]}, High={highValues[i]}, Last={lastValues[i]}, WeightAvg={weightAvgValues[i]}");
        }

        // Step 8: Export to CSV file
        var outputDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        var csvFilePath = tablePage.GenerateCsvFilePath(outputDirectory, "EpexSpotMarketData");
        
        tablePage.ExportToCsv(csvFilePath, lowValues, highValues, lastValues, weightAvgValues);
        TestContext.WriteLine($"\nCSV file saved to: {csvFilePath}");

        // Step 9: Verify results
        Assert.That(lowValues.Count, Is.GreaterThan(0), "Should have Low price values");
        Assert.That(highValues.Count, Is.GreaterThan(0), "Should have High price values");
        Assert.That(lastValues.Count, Is.GreaterThan(0), "Should have Last price values");
        Assert.That(weightAvgValues.Count, Is.GreaterThan(0), "Should have Weight Average price values");
        Assert.That(File.Exists(csvFilePath), Is.True, "CSV file should exist");

        TestContext.WriteLine($"\nTest completed successfully! Extracted {lowValues.Count} price records.");
    }

    /// <summary>
    /// Returns the browser type based on configuration.
    /// </summary>
    private IBrowserType GetBrowserType()
    {
        return BrowserSettings.BROWSER_TYPE switch
        {
            BrowserType.Chromium => _playwright.Chromium,
            BrowserType.Firefox => _playwright.Firefox,
            BrowserType.Webkit => _playwright.Webkit,
            _ => _playwright.Chromium
        };
    }
}
