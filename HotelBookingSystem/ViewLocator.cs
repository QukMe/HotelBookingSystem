using System;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using HotelsManager.ViewModels;

namespace HotelsManager
{
    public class ViewLocator : IDataTemplate
    {
        public Control? Build(object? data)
        {
            if (data is null)
            {
                return null;
            }

            var viewName = data.GetType().FullName!
                .Replace("ViewModels", "Views", StringComparison.Ordinal)
                .Replace("ViewModel", "View", StringComparison.Ordinal);

            var viewType = Type.GetType(viewName);

            if (viewType is null)
            {
                return new TextBlock { Text = $"Не найдено представление: {viewName}" };
            }

            return (Control)Activator.CreateInstance(viewType)!;
        }

        public bool Match(object? data)
        {
            return data is PageViewModel;
        }
    }
}
