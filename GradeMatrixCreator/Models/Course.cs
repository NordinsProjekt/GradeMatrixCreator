namespace GradeMatrixCreator.Models
{
    public class Course
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public List<Requirement> Requirements { get; set; }
        public List<Assessment> Assessments { get; set; }

        public Course(string name, string code)
        {
            Name = name;
            Code = code;
            Requirements = new List<Requirement>();
            Assessments = new List<Assessment>();
        }

        public override string ToString() => $"{Code} - {Name}";
    }
}
