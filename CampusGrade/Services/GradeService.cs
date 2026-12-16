
using System.Collections.Generic;
using System.Linq;
using CampusGrade.Models;

namespace CampusGrade.Services
{
    public class GradeService
    {
        public double CalculateAverage(List<Subject> subjects)
        {
            if (subjects == null || subjects.Count == 0)
                return 0;

            return subjects.Average(s => s.Mark);
        }

        public int CountPassed(List<Subject> subjects)
        {
            return subjects.Count(s => s.Mark >= 50);
        }

        public int CountFailed(List<Subject> subjects)
        {
            return subjects.Count(s => s.Mark < 50);
        }

        public int CountDistinctions(List<Subject> subjects)
        {
            return subjects.Count(s => s.Mark >= 75);
        }
    }
}
