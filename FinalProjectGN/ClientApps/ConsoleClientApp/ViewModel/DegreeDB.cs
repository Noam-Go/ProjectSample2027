using System.Linq;
using Model;

namespace ViewModel
{
    public class DegreeDB : BaseDB
    {
        private static DegreesList list = null;

        protected override BaseEntity NewEntity()
        {
            return new Degree();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Degree degree = entity as Degree;
            degree.Id = (int)reader["Id"];
            degree.DegreeName = reader["DegreeName"].ToString();
            return degree;
        }

        public DegreesList SelectAll()
        {
            command.CommandText = "SELECT * FROM DegreeTBL";
            list = new DegreesList(base.Select());
            return list;
        }

        public static Degree SelectById(int id)
        {
            if (list == null)
            {
                DegreeDB db = new DegreeDB();
                list = db.SelectAll();
            }
            return list.FirstOrDefault(d => d.Id == id);
        }
    }
}
