namespace GradeMatrixCreator.Models
{
    public class Assessment
    {
        public string Name { get; set; }
        public string Description { get; set; }

        public Assessment(string name, string description = "")
        {
            Name = name;
            Description = description;
        }

        public override string ToString() => Name;
    }
}
