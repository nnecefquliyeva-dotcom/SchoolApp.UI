
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace SchoolApp.Data
{
    public class GradeRepository
    {
        private string connectionString =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=SchoolDB;Integrated Security=True";

      
        public List<Grade> GetAllWithDetails()
        {
            List<Grade> grades = new List<Grade>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT
                        g.GradeId,
                        g.StudentId,
                        g.CourseId,
                        g.Score,
                        s.FirstName,
                        s.LastName,
                        c.CourseName
                    FROM Grades g
                    INNER JOIN Students s
                        ON g.StudentId = s.StudentId
                    INNER JOIN Courses c
                        ON g.CourseId = c.CourseId";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Grade grade = new Grade();

                    grade.GradeId = Convert.ToInt32(reader["GradeId"]);
                    grade.StudentId = Convert.ToInt32(reader["StudentId"]);
                    grade.CourseId = Convert.ToInt32(reader["CourseId"]);
                    grade.Score = Convert.ToInt32(reader["Score"]);
                    grade.FirstName = reader["FirstName"].ToString();
                    grade.LastName = reader["LastName"].ToString();
                    grade.CourseName = reader["CourseName"].ToString();

                    grades.Add(grade);
                }
            }

            return grades;
        }

   
        public decimal? GetAverageByStudent(int studentId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT AVG(Score * 1.0)
                    FROM Grades
                    WHERE StudentId = @StudentId";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@StudentId", studentId);

                con.Open();

                object result = cmd.ExecuteScalar();

                if (result == DBNull.Value)
                {
                    return null;
                }

                return Convert.ToDecimal(result);
            }
        }

      
        public bool ExistsByStudentAndCourse(int studentId, int courseId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT COUNT(*)
                    FROM Grades
                    WHERE StudentId = @StudentId
                    AND CourseId = @CourseId";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@StudentId", studentId);
                cmd.Parameters.AddWithValue("@CourseId", courseId);

                con.Open();

                int count = Convert.ToInt32(cmd.ExecuteScalar());

                return count > 0;
            }
        }

 
        public List<StudentItem> GetStudents()
        {
            List<StudentItem> students = new List<StudentItem>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT StudentId, FirstName, LastName
                    FROM Students";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    StudentItem student = new StudentItem();

                    student.StudentId = Convert.ToInt32(reader["StudentId"]);

                    student.FullName =
                        reader["FirstName"].ToString() + " " +
                        reader["LastName"].ToString();

                    students.Add(student);
                }
            }

            return students;
        }

        public List<CourseItem> GetCourses()
        {
            List<CourseItem> courses = new List<CourseItem>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT CourseId, CourseName
                    FROM Courses";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    CourseItem course = new CourseItem();

                    course.CourseId = Convert.ToInt32(reader["CourseId"]);
                    course.CourseName = reader["CourseName"].ToString();

                    courses.Add(course);
                }
            }

            return courses;
        }

    
        public void Add(Grade grade)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    INSERT INTO Grades
                    (StudentId, Subject, Score, CourseId)
                    VALUES
                    (
                        @StudentId,
                        (SELECT CourseName FROM Courses WHERE CourseId = @CourseId),
                        @Score,
                        @CourseId
                    )";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@StudentId", grade.StudentId);
                cmd.Parameters.AddWithValue("@CourseId", grade.CourseId);
                cmd.Parameters.AddWithValue("@Score", grade.Score);

                con.Open();

                cmd.ExecuteNonQuery();
            }
        }

 
        public void Update(Grade grade)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    UPDATE Grades
                    SET
                        StudentId = @StudentId,
                        Subject = (SELECT CourseName FROM Courses WHERE CourseId = @CourseId),
                        CourseId = @CourseId,
                        Score = @Score
                    WHERE GradeId = @GradeId";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@GradeId", grade.GradeId);
                cmd.Parameters.AddWithValue("@StudentId", grade.StudentId);
                cmd.Parameters.AddWithValue("@CourseId", grade.CourseId);
                cmd.Parameters.AddWithValue("@Score", grade.Score);

                con.Open();

                cmd.ExecuteNonQuery();
            }
        }

     
        public void Delete(int gradeId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    DELETE FROM Grades
                    WHERE GradeId = @GradeId";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@GradeId", gradeId);

                con.Open();

                cmd.ExecuteNonQuery();
            }
        }
    }
}
