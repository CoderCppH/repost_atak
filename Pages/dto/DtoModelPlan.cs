using forum_akta_reposrt.Core.Models;

namespace forum_akta_reposrt.Pages.dto
{
    public class DtoModelPlan
    {
        public Guid Id { get; set; }
        public DateOnly LessonDay { get; set; }
        public string ProblemsDuringLessons { get; set; } = string.Empty;
        public int NumberOfHours { get; set; }
        public string FormClasses { get; set; } = string.Empty;
        public string Discipline { get; set; } = string.Empty;
        public string Group { get; set; } = string.Empty;
        }
}
