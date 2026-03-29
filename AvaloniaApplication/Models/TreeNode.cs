using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace AvaloniaApplication.Models
{
    public partial class TreeNode : ObservableObject
    {
        [ObservableProperty]
        private string _name = string.Empty;

        [ObservableProperty]
        private ObservableCollection<TreeNode>? _children;

        [ObservableProperty]
        private bool _isExpanded;

        [ObservableProperty]
        private bool _isSelected;

        public TreeNode(string name, ObservableCollection<TreeNode>? children = null)
        {
            Name = name;
            Children = children ?? new ObservableCollection<TreeNode>();
        }
    }
}
