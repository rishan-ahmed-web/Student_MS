using StudentMS.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentMS.Domain.Entities
{
    public class Department : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;

        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
