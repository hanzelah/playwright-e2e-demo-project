// =============================================================================
// FILE: BrowserSettings.cs
// PURPOSE: Central configuration for Playwright browser settings
// AUTHOR: Muhd Hanzelah Zameer Khan
// =============================================================================
// This file contains all configurable settings for browser automation.
// Modify the values below to change browser behavior.
// =============================================================================

using Microsoft.Playwright;

namespace PlaywrightDemo.Configuration;

/// <summary>
/// Centralized browser configuration settings for the EPEX SPOT scraper.
/// </summary>
public static class BrowserSettings
{
    // =========================================================================
    // HEADLESS MODE - Set to false to see the browser window
    // =========================================================================
    public const bool HEADLESS = false;

    // =========================================================================
    // BROWSER TYPE - Chromium (Chrome), Firefox, or Webkit (Safari)
    // =========================================================================
    public static readonly string BROWSER_TYPE = BrowserType.Chromium;

    // =========================================================================
    // VIEWPORT - Screen resolution (1920x1080 as per assignment requirement)
    // =========================================================================
    public const int VIEWPORT_WIDTH = 1920;
    public const int VIEWPORT_HEIGHT = 1080;

    // =========================================================================
    // TIMEOUT - Maximum wait time for page elements (in milliseconds)
    // =========================================================================
    public const int DEFAULT_TIMEOUT_MS = 30000;

    // =========================================================================
    // SLOW MOTION - Delay between actions (0 = normal speed)
    // =========================================================================
    public const int SLOW_MOTION_MS = 0;

    // =========================================================================
    // TARGET URL - EPEX SPOT Market Results page
    // =========================================================================
    public const string TARGET_URL = "https://www.epexspot.com/en/market-results?market_area=GB&auction=&trading_date=&delivery_date=2026-01-30&underlying_year=&modality=Continuous&sub_modality=&technology=&data_mode=table&period=&production_period=&product=30";

    // =========================================================================
    // USER AGENT - Browser identification string
    // =========================================================================
    public const string USER_AGENT = 
        "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 " +
        "(KHTML, like Gecko) Chrome/121.0.0.0 Safari/537.36";

    /// <summary>
    /// Returns browser launch options with headless and slow motion settings.
    /// </summary>
    public static BrowserTypeLaunchOptions GetLaunchOptions()
    {
        return new BrowserTypeLaunchOptions
        {
            Headless = HEADLESS,
            SlowMo = SLOW_MOTION_MS
        };
    }

    /// <summary>
    /// Returns browser context options with viewport and user agent settings.
    /// </summary>
    public static BrowserNewContextOptions GetContextOptions()
    {
        return new BrowserNewContextOptions
        {
            ViewportSize = new ViewportSize
            {
                Width = VIEWPORT_WIDTH,
                Height = VIEWPORT_HEIGHT
            },
            UserAgent = USER_AGENT,
            IgnoreHTTPSErrors = true,
            Locale = "en-US"
        };
    }
}
