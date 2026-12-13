using System;
using System.Collections.Generic;
using Model;

namespace ViewModel
{
    public class LessonDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new Lesson();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Lesson lesson = entity as Lesson;
            // שים לב: ב-SQL שם עמודת המפתח הוא ID
            lesson.Id = (int)reader["ID"];

            int studentId = (int)reader["StudentId"];
            StudentDB studentDB = new StudentDB();
            lesson.Student = studentDB.SelectById(studentId);

            int teacherId = (int)reader["TeacherId"];
            TeacherDB teacherDB = new TeacherDB();
            lesson.Teacher = teacherDB.SelectById(teacherId);

            int courseId = (int)reader["CourseId"];
            CourseDB courseDB = new CourseDB();
            lesson.Course = courseDB.SelectById(courseId);

            // הטיפול ב-SMALLINT או INT שעלול להיות NULL במסד הנתונים
            lesson.Grade = reader["Grade"] != DBNull.Value ? Convert.ToInt32(reader["Grade"]) : (int?)null;

            int semesterInAYearId = (int)reader["SemesterInAYearId"];
            lesson.SemesterInAYear = SemesterInAYearDB.SelectById(semesterInAYearId);

            return lesson;
        }

        public LessonsList SelectAll()
        {
            command.CommandText = "SELECT * FROM LessonTBL";
            return new LessonsList(base.Select());
        }

        public Lesson SelectById(int id)
        {
            command.CommandText = $"SELECT * FROM LessonTBL WHERE ID = {id}";
            List<BaseEntity> list = base.Select();
            if (list.Count == 1)
                return list[0] as Lesson;
            return null;
        }

        public LessonsList SelectByStudentId(int studentId)
        {
            command.CommandText = $"SELECT * FROM LessonTBL WHERE StudentId = {studentId}";
            return new LessonsList(base.Select());
        }

        public LessonsList SelectByTeacherId(int teacherId)
        {
            command.CommandText = $"SELECT * FROM LessonTBL WHERE TeacherId = {teacherId}";
            return new LessonsList(base.Select());
        }
    }
}
