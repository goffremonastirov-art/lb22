using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using TextEditor.Model;
using TextEditor.Model.Services;
using TextEditor.Model.Services.Interfaces;
using TextEditor.Wpf.Helpers;
using TextEditor.Wpf.ViewModel;

namespace TextEditor.Wpf.View
{
    /// <summary>
    /// Логика взаимодействия для TreeViewExplorer.xaml
    /// </summary>
    public partial class TreeViewExplorer : UserControl
    {
        private readonly IFileService fileService;
        public TreeViewExplorer()
        {
            InitializeComponent();

            fileService = new FileService();

        }

        private async void TreeViewItem_Expanded(object sender, RoutedEventArgs e)
        {
            e.Handled = true;

            FileNode dir = (((TreeViewItem)e.OriginalSource).Header as FileNode)!;
            dir.Children.Clear();

            var subitems = await fileService.GetChildrenAsync(dir.Path);

            foreach(string file in subitems.Item1)
            {
                dir.Children.Add(FileNodeHelper.CreateFile(file));
            }
            foreach (string subdir in subitems.Item2)
            {
                dir.Children.Add(FileNodeHelper.CreateFolder(subdir));
            }
        }

        private async void TreeViewItem_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            FileNode fileNode = (((TreeViewItem)e.Source).Header as FileNode)!;
            if (fileNode.IsDirectory)
            {
                return;
            }

            var vm = (TreeViewModel)DataContext;
            e.Handled = true;

            // need to handle 
            await vm.HandleFileNodeClick(fileNode)!;
        }
    }
}
