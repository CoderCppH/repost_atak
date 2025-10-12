using forum_akta_reposrt.Core.Models;
using forum_akta_reposrt.Pages.dto;
using Microsoft.EntityFrameworkCore;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace forum_akta_reposrt.Pages
{
    public partial class PageItem : Page
    {
        public ModelPlanTask Request { get; private set; }
        public bool DialogResult { get; private set; }
        public PageItem(ModelPlanTask model)
        {
            InitializeComponent();
            DialogResult = false;
            Core.Core.db.Disciplines.Load();
            CBDiscipline.ItemsSource = Core.Core.db.Disciplines.Local.ToObservableCollection();
            Core.Core.db.Groups.Load();
            CBGroup.ItemsSource = Core.Core.db.Groups.Local.ToObservableCollection();
            Request = model;
            DataContext = Request;
        }

        private void Button_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            try
            {
                Request.LessonDay = DateOnly.Parse(lesson_date.Text);
                //MessageBox.Show($"{Request.LessonDay.ToShortDateString()} {Request.Discipline.NameDiscipline} {Request.Group.NameGroup} {Request.NumberOfHours} {form_class_correspondence.IsChecked} {Request.ProblemsDuringLessons}");
                DialogResult = true;
            }
            catch (Exception ex) 
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                DialogResult = false;
            }
        }
        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !e.Text.All(char.IsDigit);
        }
    }
}
