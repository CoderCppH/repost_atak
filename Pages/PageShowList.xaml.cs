using forum_akta_reposrt.mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace forum_akta_reposrt.Pages
{
    /// <summary>
    /// Interaction logic for PageShowList.xaml
    /// </summary>
    public partial class PageShowList : Page
    {
        public PageShowList()
        {
            InitializeComponent();
            gridPlan.DataContext = this;
            update_list();
        }

        private void gridPlan_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void btn_update_Click(object sender, RoutedEventArgs e)
        {
            update_list();
        }
        private void update_list() 
        {
            gridPlan.ItemsSource = Core.Core.db.Plans.Select(m => m.ToDtoModelPlan()).ToList();
        }
    }
}
