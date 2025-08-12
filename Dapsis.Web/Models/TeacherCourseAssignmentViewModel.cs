using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace Dapsis.Web.Models
{
    public class TeacherCourseAssignmentViewModel
    {
        public int TeacherId { get; set; }
        public string TeacherName { get; set; }
        public List<SelectListItem> AllCourses { get; set; }
        public List<int> SelectedCourseIds { get; set; }
    }
}
