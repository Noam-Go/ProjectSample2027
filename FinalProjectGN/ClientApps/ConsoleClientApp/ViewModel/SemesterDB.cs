using System.Linq;
using Model;

namespace ViewModel
{
    public class SemesterDB : BaseDB
    {
        private static SemestersList list = null;

        protected override BaseEntity NewEntity()
        {
            return new Semester();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Semester semester = entity as Semester;
            semester.Id = (int)reader["Id"];
            semester.SemesterName = reader["SemesterName"].ToString();
            return semester;
        }

        public SemestersList SelectAll()
        {
            command.CommandText = "SELECT * FROM SemesterTBL";
            list = new SemestersList(base.Select());
            return list;
        }

        public static Semester SelectById(int id)
        {
            if (list == null)
            {
                SemesterDB db = new SemesterDB();
                list = db.SelectAll();
            }
            return list.FirstOrDefault(s => s.Id == id);
        }
    }
}
