namespace GradeMatrixCreator.Models
{
    public class Requirement
    {
        public RequirementType Type { get; set; }
        public int Number { get; set; }
        public string Text { get; set; }
        public string Code => GetCode();

        public Requirement(RequirementType type, int number, string text)
        {
            Type = type;
            Number = number;
            Text = text;
        }

        private string GetCode()
        {
            string prefix = Type switch
            {
                RequirementType.Kunskap => "K",
                RequirementType.Färdighet => "F",
                RequirementType.Kompetens => "Ko",
                _ => "?"
            };
            return $"{prefix}{Number:D2}";
        }

        public override string ToString() => $"{Code}: {Text}";
    }
}
