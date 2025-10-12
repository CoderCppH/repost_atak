using forum_akta_reposrt.Core.Models;
using forum_akta_reposrt.Pages.dto;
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
            var model = new ModelPlanTask();
            var page = new Pages.PageItem(model);
            mainFrame.Navigate(page);
            MessageBox.Show(page.DialogResult.ToString());
        }

        private void btn_remove_forum_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btn_edit_forum_Click(object sender, RoutedEventArgs e)
        {
            var model = new ModelPlanTask();
            var page = new Pages.PageItem(model);
            mainFrame.Navigate(page);
            
        }

        private void btn_show_list_forum_Click(object sender, RoutedEventArgs e)
        {
            mainFrame.Navigate(new Pages.PageShowList());
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            if (mainFrame.CanGoBack) 
            {
                mainFrame.GoBack();
            }
        }

        private void btnNext_Click(object sender, RoutedEventArgs e)
        {
            if (mainFrame.CanGoForward)
            {
                mainFrame.GoForward();
            }
        }
    }
}