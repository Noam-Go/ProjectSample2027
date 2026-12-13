using System.Linq;
using Model;

namespace ViewModel
{
    public class SemesterInAYearDB : BaseDB
    {
        private static SemesterInAYearsList list = null;

        protected override BaseEntity NewEntity()
        {
            return new SemesterInAYear();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            SemesterInAYear item = entity as SemesterInAYear;
            item.Id = (int)reader["Id"];

            int semesterId = (int)reader["SemesterId"];
            item.Semester = SemesterDB.SelectById(semesterId);

            int yearId = (int)reader["YearId"];
            item.Year = AcademicYearDB.SelectById(yearId);

            return item;
        }

        public SemesterInAYearsList SelectAll()
        {
            command.CommandText = "SELECT * FROM SemesterInAYearTBL";
            list = new SemesterInAYearsList(base.Select());
            return list;
        }

        public static SemesterInAYear SelectById(int id)
        {
            if (list == null)
            {
                SemesterInAYearDB db = new SemesterInAYearDB();
                list = db.SelectAll();
            }
            return list.FirstOrDefault(s => s.Id == id);
        }
    }
}
