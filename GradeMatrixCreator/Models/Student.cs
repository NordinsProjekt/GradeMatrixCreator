namespace GradeMatrixCreator.Models
{
    public class Student
    {
        public string Name { get; set; }

        public Student(string name)
        {
            Name = name;
        }

        public override string ToString() => Name;
    }
}
