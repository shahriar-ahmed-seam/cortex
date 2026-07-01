using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;

namespace Cortex.Services;

/// <summary>
/// Handles page navigation within the app's content Frame.
/// </summary>
public sealed class NavigationService : INavigationService
{
    public Frame? Frame { get; set; }

    public bool CanGoBack => Frame?.CanGoBack ?? false;

    public bool NavigateTo(Type pageType, object? parameter = null)
    {
        if (Frame is null) return false;

        // Don't navigate to the same page type unless parameter changed
        if (Frame.Content?.GetType() == pageType) return false;

        return Frame.Navigate(pageType, parameter, new SlideNavigationTransitionInfo
        {
            Effect = SlideNavigationTransitionEffect.FromRight
        });
    }

    public void GoBack()
    {
        if (Frame?.CanGoBack == true)
        {
            Frame.GoBack(new SlideNavigationTransitionInfo
            {
                Effect = SlideNavigationTransitionEffect.FromLeft
            });
        }
    }
}
