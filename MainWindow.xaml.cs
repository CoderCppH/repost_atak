using forum_akta_reposrt.Core.Models;
using System.Windows;

namespace forum_akta_reposrt
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btn_add_forum_Click(object sender, RoutedEventArgs e)
        {
            var list_name = Core.Core.db.Disciplines.Select(g => g.NameDiscipline).ToList();
            MessageBox.Show(String.Join(Environment.NewLine, list_name));
        }

        private void btn_remove_forum_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btn_edit_forum_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btn_show_list_forum_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}