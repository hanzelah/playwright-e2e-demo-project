// =============================================================================
// FILE: BasePage.cs
// PURPOSE: Base Page Object Model class with common functionality
// AUTHOR: Muhd Hanzelah Zameer Khan
// =============================================================================
// This is the base class for all Page Objects using the POM pattern.
// Contains common methods shared across all pages.
// =============================================================================

using Microsoft.Playwright;

namespace PlaywrightDemo.Pages;

/// <summary>
/// Base class for all Page Object Models.
/// Provides common navigation and page interaction methods.
/// </summary>
public abstract class BasePage
{
    /// <summary>
    /// The Playwright page instance for browser interactions.
    /// </summary>
    protected readonly IPage _page;

    /// <summary>
    /// Initializes the base page with a Playwright page instance.
    /// </summary>
    /// <param name="page">The Playwright IPage instance</param>
    protected BasePage(IPage page)
    {
        _page = page ?? throw new ArgumentNullException(nameof(page));
    }

    /// <summary>
    /// Gets the current page URL.
    /// </summary>
    public string CurrentUrl => _page.Url;

    /// <summary>
    /// Gets the current page title.
    /// </summary>
    public async Task<string> GetTitleAsync()
    {
        return await _page.TitleAsync();
    }

    /// <summary>
    /// Navigates to the specified URL and waits for DOM content to load.
    /// </summary>
    /// <param name="url">The URL to navigate to</param>
    public async Task NavigateToAsync(string url)
    {
        await _page.GotoAsync(url, new PageGotoOptions
        {
            WaitUntil = WaitUntilState.DOMContentLoaded
        });
    }
}
