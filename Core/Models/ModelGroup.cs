using System.Windows;

namespace forum_akta_reposrt.Core.Models
{
    public class ModelGroup
    {
        public ModelGroup() { }
        private ModelGroup(Guid id, string name_group) 
        {
            Id = id;
            NameGroup = name_group;
        }
        
        public Guid Id { get; set; }
        public string NameGroup { get; set; } = String.Empty;
        public ICollection<ModelPlanTask> Plans { get; set; }

        public static ModelGroup Create(string name_group) 
        {
            if (String.IsNullOrEmpty(name_group))
                throw new ArgumentNullException($"{nameof(name_group)} v: {name_group}");
            
            if (!Valids.ValidText.IsValid(name_group))
                throw new ArgumentException($"{nameof(name_group)} v: {name_group}");

            ModelGroup model = new ModelGroup(id: Guid.NewGuid(), name_group);
            return model;
        }
    }
} 
