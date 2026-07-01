using Cortex.Models;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace Cortex.Helpers;

/// <summary>
/// Selects the appropriate DataTemplate for chat messages based on the sender role.
/// User messages get a right-aligned accent template, Assistant messages get left-aligned.
/// </summary>
public sealed class ChatTemplateSelector : DataTemplateSelector
{
    public DataTemplate? UserTemplate { get; set; }
    public DataTemplate? AssistantTemplate { get; set; }
    public DataTemplate? SystemTemplate { get; set; }

    protected override DataTemplate? SelectTemplateCore(object item, DependencyObject container)
    {
        if (item is ChatMessage message)
        {
            return message.Role switch
            {
                ChatRole.User => UserTemplate,
                ChatRole.Assistant => AssistantTemplate,
                ChatRole.System => SystemTemplate ?? AssistantTemplate,
                _ => AssistantTemplate
            };
        }
        return base.SelectTemplateCore(item, container);
    }
}
