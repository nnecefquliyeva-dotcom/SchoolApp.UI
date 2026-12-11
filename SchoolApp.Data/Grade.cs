
namespace SchoolApp.Data
{
    public class Grade
    {
        public int GradeId { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public int Score { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string CourseName { get; set; }
    }

    public class StudentItem
    {
        public int StudentId { get; set; }
        public string FullName { get; set; }
    }

    public class CourseItem
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
    }
}
