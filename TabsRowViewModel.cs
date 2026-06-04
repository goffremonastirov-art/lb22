
using System.Windows;
using System.Windows.Controls;

namespace TextEditor.Wpf.View
{
    /// <summary>
    /// Логика взаимодействия для MenuBar.xaml
    /// </summary>
    public partial class MenuBar : UserControl
    {
        public MenuBar()
        {
            InitializeComponent();
        }

        private void MenuItem_Help_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            MessageBox.Show("Text editor. Supports any file format. Ctrl+S to save.", "About", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void MenuItem_Options_Click(object sender, RoutedEventArgs e)
        {
            OptionsWindow o = new OptionsWindow();

            o.Show();
        }
    }
}
