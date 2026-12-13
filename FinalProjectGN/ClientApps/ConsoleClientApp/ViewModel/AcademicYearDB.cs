using System.Linq;
using Model;

namespace ViewModel
{
    public class AcademicYearDB : BaseDB
    {
        private static AcademicYearsList list = null;

        protected override BaseEntity NewEntity()
        {
            return new AcademicYear();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            AcademicYear year = entity as AcademicYear;
            year.Id = (int)reader["Id"];
            // שים לב: ב-SQL שם העמודה הוא AcademicYear, ובמודל המאפיין הוא AcademicYearName
            year.AcademicYearName = reader["AcademicYear"].ToString();
            return year;
        }

        public AcademicYearsList SelectAll()
        {
            command.CommandText = "SELECT * FROM AcademicYearTBL";
            list = new AcademicYearsList(base.Select());
            return list;
        }

        public static AcademicYear SelectById(int id)
        {
            if (list == null)
            {
                AcademicYearDB db = new AcademicYearDB();
                list = db.SelectAll();
            }
            return list.FirstOrDefault(y => y.Id == id);
        }
    }
}
