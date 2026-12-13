using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using Model;

namespace ViewModel
{
    /// <summary>
    /// מחלקת בסיס אבסטרקטית לשכבת מיפוי הנתונים (ViewModel / DataLayer).
    /// מרכזת את החיבור למסד הנתונים והרצת שאילתות האִחזור (Select).
    /// </summary>
    public abstract class BaseDB
    {
        private static string connectionString = $@"Data Source=(LocalDB)\MSSQLLocalDB;
                                        AttachDbFilename={Path.Combine(Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..")), "App_Data", "Database.mdf")};
                                        Integrated Security=True;
                                        Connect Timeout=30";
        protected SqlConnection connection;
        protected SqlCommand command;
        protected SqlDataReader reader;

        // מתודות אבסטרקטיות המחייבות מימוש בכל מחלקת מיפוי יורשת
        protected abstract BaseEntity NewEntity();
        protected abstract BaseEntity CreateModel(BaseEntity entity);

        public BaseDB()
        {
            connection = new SqlConnection(connectionString);
            command = new SqlCommand();
            command.Connection = connection;
        }

        // מתודת שליפה כללית לכל הטבלאות בפרויקט
        protected List<BaseEntity> Select()
        {
            List<BaseEntity> list = new List<BaseEntity>();
            try
            {
                command.Connection = connection;
                connection.Open();
                reader = command.ExecuteReader();

                while (reader.Read())
                {
                    BaseEntity entity = NewEntity();
                    list.Add(CreateModel(entity));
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
            return list;
        }
    }
}
