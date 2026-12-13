using System.Collections.Generic;
using Model;

namespace ViewModel
{
    public class UserDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new User();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            User user = entity as User;
            user.Id = (int)reader["Id"];
            user.Username = reader["Username"].ToString();
            user.PasswordHash = reader["PasswordHash"].ToString();
            user.IsActive = (bool)reader["IsActive"];

            int roleId = (int)reader["Role"];
            user.Role = RoleDB.SelectById(roleId);

            int personId = (int)reader["PersonId"];

            switch (roleId)
            {
                case 1: // Admin
                    user.Person = new AdminDB().SelectById(personId);
                    break;
                case 2: // Teacher
                    user.Person = new TeacherDB().SelectById(personId);
                    break;
                case 3: // Student
                    user.Person = new StudentDB().SelectById(personId);
                    break;
            }

            //user.Person = PersonDB.SelectPersonById(personId);

            return user;
        }

        public UsersList SelectAll()
        {
            command.CommandText = "SELECT * FROM UserTBL";
            return new UsersList(base.Select());
        }

        public User SelectById(int id)
        {
            command.CommandText = $"SELECT * FROM UserTBL WHERE Id = {id}";
            List<BaseEntity> list = base.Select();
            if (list.Count == 1)
                return list[0] as User;
            return null;
        }

        public User SelectByUsername(string username)
        {
            command.CommandText = $"SELECT * FROM UserTBL WHERE Username = N'{username}'";
            List<BaseEntity> list = base.Select();
            if (list.Count == 1)
                return list[0] as User;
            return null;
        }
    }
}
