using Microsoft.UI.Xaml.Controls;

namespace Cortex.Services;

/// <summary>
/// Service for handling page navigation within the app's Frame.
/// </summary>
public interface INavigationService
{
    /// <summary>
    /// Gets or sets the Frame used for navigation.
    /// </summary>
    Frame? Frame { get; set; }

    /// <summary>
    /// Whether the navigation stack allows going back.
    /// </summary>
    bool CanGoBack { get; }

    /// <summary>
    /// Navigate to a page by type, with optional parameter.
    /// </summary>
    bool NavigateTo(Type pageType, object? parameter = null);

    /// <summary>
    /// Navigate back in the stack.
    /// </summary>
    void GoBack();
}
