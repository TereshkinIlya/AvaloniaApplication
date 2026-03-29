using Avalonia.Controls;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Styling;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaApplication.Controls
{
    public class CustomTreeView : TreeView
    {
        static CustomTreeView()
        {
            // Загружаем тему из ресурсов
            var uri = new Uri("avares://AvaloniaApplication/Templates/CustomTreeView.axaml");
            var resourceDictionary = new ResourceDictionary();
            resourceDictionary.MergedDictionaries.Add(new ResourceInclude(uri) { Source = uri });

            // Устанавливаем тему для самого CustomTreeView
            if (resourceDictionary.TryGetResource(typeof(CustomTreeView), null, out var res) &&
                res is ControlTheme ctrlTheme)
            {
                ThemeProperty.OverrideDefaultValue<CustomTreeView>(ctrlTheme);
            }

            // ВАЖНО: Устанавливаем тему для TreeViewItem ВНУТРИ CustomTreeView
            if (resourceDictionary.TryGetResource("CustomTreeViewItemTheme", null, out var itemTheme) &&
                itemTheme is ControlTheme treeViewItemTheme)
            {
                // Применяем тему ко всем TreeViewItem внутри CustomTreeView
                TreeViewItem.ThemeProperty.OverrideDefaultValue<TreeViewItem>(treeViewItemTheme);
            }
        }
    }
}
