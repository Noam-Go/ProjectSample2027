using System.Collections.Generic;
using Model;

namespace ViewModel
{
    public class CourseDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new Course();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Course course = entity as Course;
            course.Id = (int)reader["Id"];
            course.CourseName = reader["CourseName"].ToString();
            course.Description = reader["Description"].ToString();
            course.Credits = (int)reader["Credits"];
            return course;
        }

        public CoursesList SelectAll()
        {
            command.CommandText = "SELECT * FROM CourseTBL";
            return new CoursesList(base.Select());
        }

        public Course SelectById(int id)
        {
            command.CommandText = $"SELECT * FROM CourseTBL WHERE Id = {id}";
            List<BaseEntity> list = base.Select();
            if (list.Count == 1)
                return list[0] as Course;
            return null;
        }

        public CoursesList SelectByName(string courseName)
        {
            command.CommandText = $"SELECT * FROM CourseTBL WHERE CourseName LIKE N'%{courseName}%'";
            return new CoursesList(base.Select());
        }
    }
}
