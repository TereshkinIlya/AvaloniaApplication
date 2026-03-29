using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.VisualTree;
using AvaloniaApplication.ViewModels;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace AvaloniaApplication.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Добавляем начальные вкладки
            AddTab("Tab 1", "Content for Tab 1");
            AddTab("Tab 2", "Content for Tab 2");
            AddTab("Tab 3", "Content for Tab 3");

            // Добавляем кнопку добавления
            AddAddTabButton();
            
            // Подписка на закрытие вкладок
            MainTabControl.AddHandler(Button.ClickEvent, OnCloseButtonClick);
        }

        private void AddTab(string header, string content)
        {
            var tab = new TabItem
            {
                Header = header,
                Content = new TextBlock
                {
                    Text = content,
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(24)
                },
                Classes = { "css-tab" }
            };

            // Вставляем перед кнопкой добавления
            var addButton = MainTabControl.Items
                .OfType<TabItem>()
                .FirstOrDefault(t => t.Classes.Contains("plus-tab"));

            if (addButton != null)
            {
                var index = MainTabControl.Items.IndexOf(addButton);
                MainTabControl.Items.Insert(index, tab);
            }
            else
            {
                MainTabControl.Items.Add(tab);
            }

            MainTabControl.SelectedItem = tab;
        }

        private void AddAddTabButton()
        {
            var addButton = new TabItem
            {
                Classes = { "plus-tab" },
                Content = new TextBlock { Text = "Click + to add tab" }
            };

            addButton.PointerPressed += (s, e) =>
            {
                var count = MainTabControl.Items
                    .OfType<TabItem>()
                    .Count(t => t.Classes.Contains("css-tab")) + 1;

                AddTab($"Tab {count}", $"Content for Tab {count}");

                e.Handled = true;
            };

            MainTabControl.Items.Add(addButton);
        }

        private void OnCloseButtonClick(object? sender, RoutedEventArgs e)
        {
            if (e.Source is Button btn && btn.Name == "CloseButton")
            {
                var tabToClose = btn.GetLogicalAncestors().OfType<TabItem>().FirstOrDefault();
                if (tabToClose == null) return;

                var activeTab = MainTabControl.SelectedItem as TabItem;
                var isClosingActiveTab = (activeTab == tabToClose);
                var index = MainTabControl.Items.IndexOf(tabToClose);

                MainTabControl.Items.Remove(tabToClose);

                if (isClosingActiveTab)
                {
                    MainTabControl.SelectedIndex = Math.Max(0, index - 1);
                }

                e.Handled = true;
            }
        }
    }
}