using Dapsis.Data.Contexts;
using Dapsis.Domain.Entities;
using Microsoft.EntityFrameworkCore;

var options = new DbContextOptionsBuilder<DapsisDbContext>()
    .UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=CourseAppDb;Trusted_Connection=True;")
    .Options;

using var context = new DapsisDbContext(options);

context.Database.EnsureCreated();

if (!context.Courses.Any() && !context.Teachers.Any())
{
    // Hocalar
    var teacher1 = new Teacher { FullName = "Mehmet Yılmaz" };
    var teacher2 = new Teacher { FullName = "Ali Kaya" };

    // Dersler
    var course1 = new Course { Title = "Veritabanı" };
    var course2 = new Course { Title = "Java" };
    var course3 = new Course { Title = "Web Programlama" };

    // Ders - Hoca eşleştirmeleri
    var ct1 = new CourseTeacher { Course = course1, Teacher = teacher1 };
    var ct2 = new CourseTeacher { Course = course1, Teacher = teacher2 };
    var ct3 = new CourseTeacher { Course = course2, Teacher = teacher1 };
    var ct4 = new CourseTeacher { Course = course3, Teacher = teacher2 };

    course1.CourseTeachers = new List<CourseTeacher> { ct1, ct2 };
    course2.CourseTeachers = new List<CourseTeacher> { ct3 };
    course3.CourseTeachers = new List<CourseTeacher> { ct4 };

    context.AddRange(teacher1, teacher2, course1, course2, course3);
    context.SaveChanges();

    Console.WriteLine("Ders ve hoca örnek verileri başarıyla eklendi.");
}
else
{
    Console.WriteLine("Veriler zaten mevcut.");
}
