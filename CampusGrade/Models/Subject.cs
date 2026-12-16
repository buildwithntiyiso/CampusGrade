namespace CampusGrade.Models
{
    public class Subject
    {
        public int SubjectId { get; set; }

        public string SubjectName { get; set; } = string.Empty;

        public double Mark { get; set; }

        public string Grade
        {
            get
            {
                if (Mark >= 75)
                    return "Distinction";
                else if (Mark >= 70)
                    return "Merit";
                else if (Mark >= 50)
                    return "Pass";
                else
                    return "Fail";
            }
        }

        public string Status
        {
            get
            {
                return Mark >= 50 ? "Passed" : "Failed";
            }
        }
    }
}