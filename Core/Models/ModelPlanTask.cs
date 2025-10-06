namespace forum_akta_reposrt.Core.Models
{
    public class ModelPlanTask
    {
        public ModelPlanTask() { }
        private ModelPlanTask(
            Guid id, 
            DateOnly lesson_day, 
            string problem_during_lessons, 
            int number_of_hours, 
            FormClassesStatus form_classes, 
            ModelDiscipline discipline, 
            ModelGroup group) 
        {
            Id = id;
            LessonDay = lesson_day;
            ProblemsDuringLessons = problem_during_lessons;
            NumberOfHours = number_of_hours;
            FormClasses = form_classes;
            Group = group;
            Discipline = discipline;
        }
        public Guid Id { get; set; }
        public DateOnly LessonDay { get; set; }
        public string ProblemsDuringLessons { get; set; } = string.Empty;
        public int NumberOfHours { get; set; }
        public FormClassesStatus FormClasses { get; set; }
        public ModelDiscipline Discipline { get; set; }
        public Guid IdDiscipline { get; set; }
        public ModelGroup Group { get; set; }
        public Guid IdGroup { get; set; }

        public static ModelPlanTask Create(
            DateOnly lesson_day,
            string problem_during_lessons,
            int number_of_hours,
            FormClassesStatus form_classes,
            ModelDiscipline discipline,
            ModelGroup group) 
        {
            if (String.IsNullOrEmpty(problem_during_lessons))
                throw new ArgumentNullException(nameof(problem_during_lessons));

            if(!Valids.ValidNumber.IsValid(number_of_hours))
                throw new ArgumentException(nameof(number_of_hours));


            ModelPlanTask model = new ModelPlanTask(
                id: Guid.NewGuid(),
                lesson_day,
                problem_during_lessons,
                number_of_hours,
                form_classes,
                discipline,
                group);

            return model;
        }
    }
}
