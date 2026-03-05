# EPEX SPOT Market Data Scraper

**Author:** Muhd Hanzelah Zameer Khan  

## Overview

This project scrapes market price data from the EPEX SPOT Market Results page using Playwright browser automation. It extracts the following price columns and exports them to a CSV file:

- Low (£/MWh)
- High (£/MWh)
- Last (£/MWh)
- Weight Avg. (£/MWh)

## Requirements

- .NET 8.0 SDK
- Playwright browsers (installed automatically)

## How to Run

```powershell
# Run the test
dotnet test

# Or use the script
.\RunTests.ps1
```

## Project Structure

```
EpexSpotScraper/
├── Configuration/
│   └── BrowserSettings.cs    # Browser and URL settings
├── Pages/
│   ├── BasePage.cs           # Base Page Object Model class
│   └── TablePage.cs          # EPEX SPOT table page object
├── Tests/
│   └── EpexSpotTests.cs      # Main test file
├── EpexSpotScraper.csproj    # Project file
└── README.md                 # This file
```

## Configuration

Edit `Configuration/BrowserSettings.cs` to change:

| Setting | Description |
|---------|-------------|
| `HEADLESS` | `true` = hidden browser, `false` = visible browser |
| `BROWSER_TYPE` | `Chromium`, `Firefox`, or `Webkit` |
| `VIEWPORT_WIDTH/HEIGHT` | Screen resolution (default: 1920x1080) |
| `TARGET_URL` | EPEX SPOT Market Results URL |

## Output

The test creates a CSV file in the `Output` folder:

```
bin/Debug/net8.0/Output/EpexSpotMarketData_YYYYMMDD_HHMMSS.csv
```

CSV format:
```csv
Low (£/MWh),High (£/MWh),Last (£/MWh),Weight Avg. (£/MWh)
45.50,48.20,47.00,46.85
44.00,46.50,45.20,45.10
...
```

## Test Steps

1. Opens Chrome browser at 1920x1080 resolution
2. Navigates to EPEX SPOT Market Results page
3. Waits for the data table to load
4. Extracts Low, High, Last, and Weight Average price columns
5. Exports the scraped data to a CSV file
