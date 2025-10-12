
using forum_akta_reposrt.Core.Models;
using forum_akta_reposrt.Pages.dto;

namespace forum_akta_reposrt.mapping
{
    static class MappingModelToDto
    {
        public static DtoModelPlan ToDtoModelPlan(this ModelPlanTask plan) 
        {
            var model = new DtoModelPlan()
            {
                Id = plan.Id,
                LessonDay = plan.LessonDay,
                Discipline = plan.Discipline.NameDiscipline,
                FormClasses = plan.FormClasses.ToString(),
                Group = plan.Group.NameGroup,
                NumberOfHours = plan.NumberOfHours,
                ProblemsDuringLessons = plan.ProblemsDuringLessons
            };
            return model; 
        }
    }
}
