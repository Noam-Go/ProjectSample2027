using System.Linq;
using Model;

namespace ViewModel
{
    public class StudentStatusDB : BaseDB
    {
        private static StudentStatusesList list = null;

        protected override BaseEntity NewEntity()
        {
            return new StudentStatus();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            StudentStatus status = entity as StudentStatus;
            status.Id = (int)reader["Id"];
            status.StatusName = reader["StatusName"].ToString();
            return status;
        }

        public StudentStatusesList SelectAll()
        {
            command.CommandText = "SELECT * FROM StudentStatusTBL";
            list = new StudentStatusesList(base.Select());
            return list;
        }

        public static StudentStatus SelectById(int id)
        {
            if (list == null)
            {
                StudentStatusDB db = new StudentStatusDB();
                list = db.SelectAll();
            }
            return list.FirstOrDefault(s => s.Id == id);
        }
    }
}
