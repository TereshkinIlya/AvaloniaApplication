using Avalonia.Controls;
using AvaloniaApplication.Models;
using AvaloniaApplication.TempData;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Xml.Linq;

namespace AvaloniaApplication.ViewModels;
public partial class MainWindowViewModel : ViewModelBase
{
    [ObservableProperty]
    private ObservableCollection<TreeNode> _nodes;
    private MainTree _mainTreeData;
    
    public MainWindowViewModel()
    {
        _mainTreeData = new MainTree();
        _nodes = new ObservableCollection<TreeNode>(_mainTreeData.Nodes);
    }
}

