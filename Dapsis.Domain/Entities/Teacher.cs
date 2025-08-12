using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dapsis.Domain.Entities
{
    public class Teacher
    {

        public int Id { get; set; }
        public string FullName { get; set; }


        public List<CourseTeacher> CourseTeachers { get; set; } = new();
        public List<StudentCourse> StudentCourses { get; set; } = new();
    }
}
