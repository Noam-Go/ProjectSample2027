using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace ViewModel
{
    // שלב שלישי הורשה ממחלקת בסיס PersonDB, שמכילה את כל הקוד המשותף לכל מחלקות המיפוי
    public class StudentDB //: PersonDB 
    {

        private string connectionString = $@"Data Source=(LocalDB)\MSSQLLocalDB;
                                        AttachDbFilename={Path.Combine(Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\")), "App_Data", "Database.mdf")};
                                        Integrated Security=True;
                                        Connect Timeout=30";
        private SqlConnection connection;
        private SqlCommand command;
        private SqlDataReader reader;

        public StudentDB()
        {
            connection = new SqlConnection(connectionString);
            command = new SqlCommand();
            command.Connection = connection;
        }

        // שלב ראשון: מימוש המתודה SelectAll() מתוך StudentDB

        public StudentsList SelectAll()
        {
            command.CommandText = "SELECT *, PersonTBL.Id AS Id FROM (PersonTBL INNER JOIN StudentTBL ON PersonTBL.Id = StudentTBL.Id)";
            StudentsList studentsList = new StudentsList();

            try
            {
                connection.Open();
                reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Student student = new Student();
                    student.Id = (int)reader["Id"];
                    student.FirstName = reader["FirstName"].ToString();
                    student.LastName = reader["LastName"].ToString();
                    student.Phone = reader["Phone"].ToString();
                    student.Birthday = (DateTime)reader["Birthday"];
                    student.Street = reader["Street"].ToString();
                    student.HouseNumber = (int)reader["HouseNumber"];
                    // טיפול בערך NULL אפשרי במיקוד (כמו אצל נועה גולן ב-SQL)
                    student.ZipCode = reader["ZipCode"] != DBNull.Value ? reader["ZipCode"].ToString() : null;

                    // תרגום מפתחות זרים ליחסי הכלה
                    int cityId = (int)reader["CityId"];
                    student.City = CityDB.SelectById(cityId);

                    int degreeId = (int)reader["LearnToDegreeId"];
                    student.LearnToDegree = DegreeDB.SelectById(degreeId);

                    int statusId = (int)reader["StudentStatusId"];
                    student.StudentStatus = StudentStatusDB.SelectById(statusId);

                    student.RegistrationDate = (DateTime)reader["RegistrationDate"];

                    studentsList.Add(student);
                }
            }
            catch (Exception e)
            {
                System.Diagnostics.Debug.WriteLine(e.Message);
            }
            finally
            {
                if (reader != null) reader.Close();
                if (connection.State == ConnectionState.Open) connection.Close();
            }
            return studentsList;
        }

        //// מתוך StudentDB בשלב השני
        //public StudentsList SelectAll()
        //{
        //    command.CommandText = "SELECT *, PersonTBL.Id AS Id FROM (PersonTBL INNER JOIN StudentTBL ON PersonTBL.Id = StudentTBL.Id)";
        //    return Select();
        //}

        //public StudentsList SelectByName(string firstName, string lastName)
        //{
        //    command.CommandText = $"SELECT *, PersonTBL.Id AS Id FROM (PersonTBL INNER JOIN StudentTBL ON PersonTBL.Id = StudentTBL.Id) " +
        //                          $"WHERE FirstName = N'{firstName}' AND LastName = N'{lastName}'";
        //    return Select();
        //}

        //public Student SelectById(int id)
        //{
        //    command.CommandText = $"SELECT *, PersonTBL.Id AS Id FROM (PersonTBL INNER JOIN StudentTBL ON PersonTBL.Id = StudentTBL.Id) " +
        //                          $"WHERE PersonTBL.Id = {id}";
        //    StudentsList list = Select();
        //    if (list.Count == 1)
        //        return list[0];
        //    return null;
        //}

        //// מתודה אחידה להרצת השאילתה
        //private StudentsList Select()
        //{
        //    StudentsList studentsList = new StudentsList();
        //    try
        //    {
        //        connection.Open();
        //        reader = command.ExecuteReader();
        //        while (reader.Read())
        //        {
        //            Student student = new Student();
        //            studentsList.Add(CreateModel(student));
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        System.Diagnostics.Debug.WriteLine(e.Message);
        //    }
        //    finally
        //    {
        //        if (reader != null) reader.Close();
        //        if (connection.State == ConnectionState.Open) connection.Close();
        //    }
        //    return studentsList;
        //}

        //// מתודה נפרדת לבניית האובייקט (בהמשך תפוצל בין PersonDB ל-StudentDB)
        //private Student CreateModel(Student student)
        //{
        //    student.Id = (int)reader["Id"];
        //    student.FirstName = reader["FirstName"].ToString();
        //    student.LastName = reader["LastName"].ToString();
        //    // ... שאר השדות
        //    return student;
        //}



        //// שלב שלישי: מימוש המתודות האבסטרקטיות של מחלקת הבסיס PersonDB
        //protected override BaseEntity NewEntity()
        //{
        //    return new Student();
        //}

        //protected override BaseEntity CreateModel(BaseEntity entity)
        //{
        //    Student student = entity as Student;
        //    base.CreateModel(student); // שלב א': מילוי פרטי PersonTBL במחלקת האב

        //    // שלב ב': מילוי הפרטים הייחודיים מטבלת StudentTBL
        //    int degreeId = (int)reader["LearnToDegreeId"];
        //    student.LearnToDegree = DegreeDB.SelectById(degreeId);

        //    int statusId = (int)reader["StudentStatusId"];
        //    student.StudentStatus = StudentStatusDB.SelectById(statusId);

        //    student.RegistrationDate = (DateTime)reader["RegistrationDate"];

        //    return student;
        //}

        //public StudentsList SelectAll()
        //{
        //    command.CommandText = "SELECT *, PersonTBL.Id AS Id FROM (PersonTBL INNER JOIN StudentTBL ON PersonTBL.Id = StudentTBL.Id)";
        //    return new StudentsList(base.Select());
        //}

        //public StudentsList SelectByName(string firstName, string lastName)
        //{
        //    command.CommandText = $"SELECT *, PersonTBL.Id AS Id FROM (PersonTBL INNER JOIN StudentTBL ON PersonTBL.Id = StudentTBL.Id) " +
        //                          $"WHERE FirstName = N'{firstName}' AND LastName = N'{lastName}'";
        //    return new StudentsList(base.Select());
        //}

        //public Student SelectById(int id)
        //{
        //    command.CommandText = $"SELECT *, PersonTBL.Id AS Id FROM (PersonTBL INNER JOIN StudentTBL ON PersonTBL.Id = StudentTBL.Id) " +
        //                          $"WHERE PersonTBL.Id = {id}";
        //    List<BaseEntity> list = base.Select();
        //    if (list.Count == 1)
        //        return list[0] as Student;
        //    return null;
        //}
        ///// <summary>
        ///// טעינת רשימת השיעורים הפנימית (LessonsList) של הסטודנט ממסד הנתונים
        ///// </summary>
        //public void LoadLessons(Student student)
        //{
        //    if (student == null) return;
        //    LessonDB lessonDB = new LessonDB();
        //    student.LessonsList = lessonDB.SelectByStudentId(student.Id);
        //}



    }
}
