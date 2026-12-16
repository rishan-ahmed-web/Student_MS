using StudentMS.Domain.Common;
using StudentMS.Domain.Enums;
using StudentMS.Domain.Rules;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentMS.Domain.Entities
{
    public class Enrollment : BaseEntity
    {
        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;

        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;

        public decimal? Marks { get; private set; }
        public Grade? Grade { get; private set; }

       
        public void AssignMarks(decimal marks)
        {
            Marks = marks;
            Grade = GradeCalculator.Calculate(marks);
        }
    }
}
