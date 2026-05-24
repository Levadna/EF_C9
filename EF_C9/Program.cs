namespace EF_C9
{
    public class Program
    {
        static void Main(string[] args)
        {
            //ДОДАТКОВЕ ЗАВДАННЯ 
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            string connectionString =
                "Server=DESKTOP-J9RHBMO;Database=SchoolDb;Integrated Security=True;TrustServerCertificate=True;";
            var service = new Service(connectionString);
            //1
            var januaryStudents = service.GetAllStudents()
                .Where(s => s.BirthDate.Month == 1)
                .ToList();
            Console.WriteLine("Students born in January: ");
            foreach (var student in januaryStudents)
            {
                Console.WriteLine($"\t ->{student.FirstName} {student.LastName}");
            }
            Console.WriteLine();
            //2
            var popularCourses = service.GetAllCourses()
                .Where(c => service.GetAllStudents()
                    .Count(s => service.GetCoursesByStudent(s.Id)
                    .Any(cs => cs.Id == c.Id)) > 5)
                .ToList();
            Console.WriteLine("Courses with more than 5 students: ");
            foreach (var course in popularCourses)
            {
                Console.WriteLine($"\t ->{course.CourseName}");
            }
            Console.WriteLine();
            //3
            var groupedStudents = service.GetAllStudents()
                .GroupBy(s => s.BirthDate.Year)
                .ToList();
            Console.WriteLine("Students grouped by birth year: ");
            foreach (var group in groupedStudents)
            {
                Console.WriteLine($"\tYear: {group.Key}");
                foreach (var student in group)
                {
                    Console.WriteLine($"\t ->{student.FirstName} {student.LastName}");
                }
            }
            Console.WriteLine();
            //4
            var studentsWithS = service.GetAllStudents()
                .Where(s => s.LastName.EndsWith("s"))
                .ToList();

            Console.WriteLine("Students with last name ending with s: ");
            foreach (var student in studentsWithS)
            {
                Console.WriteLine($"\t ->{student.FirstName} {student.LastName}");
            }
            Console.WriteLine();
            //5
            var smallCourses = service.GetAllCourses()
                .Where(c =>
                {
                    var count = service.GetAllStudents()
                        .Count(s => service.GetCoursesByStudent(s.Id)
                        .Any(cs => cs.Id == c.Id));

                    return count == 1 || count == 2;
                })
                .ToList();
            Console.WriteLine("Courses with 1 or 2 students: ");
            foreach (var course in smallCourses)
            {
                Console.WriteLine($"\t ->{course.CourseName}");
            }
            Console.WriteLine();
            //6
            var activeStudents = service.GetAllStudents()
                .Where(s => service.GetCoursesByStudent(s.Id).Count() > 2)
                .ToList();
            Console.WriteLine("Students with more than 2 courses: ");
            foreach (var student in activeStudents)
            {
                Console.WriteLine($"\t ->{student.FirstName} {student.LastName}");
            }

            Console.WriteLine();
            //7
            var longNames = service.GetAllStudents()
                .Where(s => s.FirstName.Length > 4)
                .ToList();

            Console.WriteLine("Students with name longer than 4 chars: ");
            foreach (var student in longNames)
            {
                Console.WriteLine($"\t ->{student.FirstName}");
            }
            Console.WriteLine();

            Console.ReadKey();
        }
    }
}