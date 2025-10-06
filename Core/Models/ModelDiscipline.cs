namespace forum_akta_reposrt.Core.Models
{
    public class ModelDiscipline
    {
        public ModelDiscipline() { }
        private ModelDiscipline(Guid id, string name_discipline)
        {
            Id = id;
            NameDiscipline = name_discipline;
        }

        public Guid Id { get; set; }
        public string NameDiscipline { get; set; } = string.Empty;
        public ICollection<ModelPlanTask> Plans { get; set; }

        public static ModelDiscipline Create(string name_discipline) 
        {
            if (String.IsNullOrEmpty(name_discipline))
                throw new ArgumentNullException(nameof(name_discipline));

            if (!Valids.ValidText.IsValid(name_discipline))
                throw new ArgumentException($"{nameof(name_discipline)} v: {name_discipline}");

            ModelDiscipline model = new ModelDiscipline(id: Guid.NewGuid(), name_discipline);
            return model;
        }
    }
}
