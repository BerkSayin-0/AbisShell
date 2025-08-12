using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace Dapsis.Web.Models
{
    public class CourseTeacherSelectionViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string SurName { get; set; }

        public List<SelectListItem> AvailableCourseTeachers { get; set; } = new();
        public List<string> SelectedCourseTeacherPairs { get; set; } = new();
    }

}
