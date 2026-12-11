
using System;
using System.Collections.Generic;
using SchoolApp.Data;

namespace SchoolApp.Business
{
    public class GradeService
    {
        private GradeRepository repository;

        public GradeService()
        {
            repository = new GradeRepository();
        }

        
        public List<Grade> GetAllWithDetails()
        {
            return repository.GetAllWithDetails();
        }

 
        public List<StudentItem> GetStudents()
        {
            return repository.GetStudents();
        }

       
        public List<CourseItem> GetCourses()
        {
            return repository.GetCourses();
        }

     
        public decimal? GetAverageByStudent(int studentId)
        {
            return repository.GetAverageByStudent(studentId);
        }

        
        public void AddGrade(Grade grade)
        {
            
            if (grade.Score < 0 || grade.Score > 100)
            {
                throw new Exception("Qiymet 0-100 araliginda olmalidir!");
            }

            bool exists = repository.ExistsByStudentAndCourse(
                grade.StudentId,
                grade.CourseId
            );

            if (exists)
            {
                throw new Exception(
                    "Bu telebe ucun bu fenden artiq qiymet movcuddur!"
                );
            }

            repository.Add(grade);
        }
        public void UpdateGrade(Grade grade)
        {
            if (grade.Score < 0 || grade.Score > 100)
            {
                throw new Exception("Qiymet 0-100 araliginda olmalidir!");
            }

         
            List<Grade> grades = repository.GetAllWithDetails();

            foreach (Grade item in grades)
            {
                if (item.StudentId == grade.StudentId &&
                    item.CourseId == grade.CourseId &&
                    item.GradeId != grade.GradeId)
                {
                    throw new Exception(
                        "Bu telebe ucun bu fenden artiq qiymet movcuddur!"
                    );
                }
            }

            repository.Update(grade);
        }

     
        public void DeleteGrade(int gradeId)
        {
            repository.Delete(gradeId);
        }
    }
}
