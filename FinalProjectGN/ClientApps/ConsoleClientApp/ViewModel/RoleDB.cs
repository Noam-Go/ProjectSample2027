using System.Linq;
using Model;

namespace ViewModel
{
    public class RoleDB : BaseDB
    {
        private static RolesList list = null;

        protected override BaseEntity NewEntity()
        {
            return new Role();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Role role = entity as Role;
            role.Id = (int)reader["Id"];
            role.RoleName = reader["RoleName"] != System.DBNull.Value ? reader["RoleName"].ToString() : string.Empty;
            return role;
        }

        public RolesList SelectAll()
        {
            command.CommandText = "SELECT * FROM RoleTBL";
            list = new RolesList(base.Select());
            return list;
        }

        public static Role SelectById(int id)
        {
            if (list == null)
            {
                RoleDB db = new RoleDB();
                list = db.SelectAll();
            }
            return list.FirstOrDefault(r => r.Id == id);
        }
    }
}
