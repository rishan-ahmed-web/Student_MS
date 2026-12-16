using StudentMS.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentMS.Domain.Rules
{
    public static class GradeCalculator
    {

        public const decimal MinMarks = 0m;
        public const decimal MaxMarks = 100m;

        public static Grade Calculate(decimal marks)
        {
            if (marks < MinMarks || marks > MaxMarks)
                throw new ArgumentOutOfRangeException(
                    nameof(marks), marks, "Marks must be between 0 and 100.");

            return marks switch
            {
                >= 80m => Grade.APlus,
                >= 70m => Grade.A,
                >= 60m => Grade.B,
                >= 50m => Grade.C,
                >= 40m => Grade.D,
                _ => Grade.F
            };
        }

        public static string ToDisplayText(Grade grade) => grade switch
        {
            Grade.APlus => "A+",
            _ => grade.ToString()
        };
    }
}
