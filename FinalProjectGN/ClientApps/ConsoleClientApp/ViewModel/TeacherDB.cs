using System;
using System.Collections.Generic;
using Model;

namespace ViewModel
{
    public class TeacherDB : PersonDB
    {
        protected override BaseEntity NewEntity()
        {
            return new Teacher();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Teacher teacher = entity as Teacher;
            base.CreateModel(teacher);

            teacher.HireDate = (DateTime)reader["HireDate"];

            int rankId = (int)reader["AcademicRankId"];
            teacher.AcademicRank = AcademicRankDB.SelectById(rankId);

            return teacher;
        }

        public TeachersList SelectAll()
        {
            command.CommandText = "SELECT *, PersonTBL.Id AS Id FROM (PersonTBL INNER JOIN TeacherTBL ON PersonTBL.Id = TeacherTBL.Id)";
            return new TeachersList(base.Select());
        }

        public TeachersList SelectByName(string firstName, string lastName)
        {
            command.CommandText = $"SELECT *, PersonTBL.Id AS Id FROM (PersonTBL INNER JOIN TeacherTBL ON PersonTBL.Id = TeacherTBL.Id) " +
                                  $"WHERE FirstName = N'{firstName}' AND LastName = N'{lastName}'";
            return new TeachersList(base.Select());
        }

        public Teacher SelectById(int id)
        {
            command.CommandText = $"SELECT *, PersonTBL.Id AS Id FROM (PersonTBL INNER JOIN TeacherTBL ON PersonTBL.Id = TeacherTBL.Id) " +
                                  $"WHERE PersonTBL.Id = {id}";
            List<BaseEntity> list = base.Select();
            if (list.Count == 1)
                return list[0] as Teacher;
            return null;
        }

        /// <summary>
        /// טעינת רשימת השיעורים הפנימית (LessonsList) שהמרצה מלמד ממסד הנתונים
        /// </summary>
        public void LoadLessons(Teacher teacher)
        {
            if (teacher == null) return;
            LessonDB lessonDB = new LessonDB();
            teacher.LessonsList = lessonDB.SelectByTeacherId(teacher.Id);
        }
    }
}
