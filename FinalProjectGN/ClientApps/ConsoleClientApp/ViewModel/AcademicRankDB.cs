using System.Linq;
using Model;

namespace ViewModel
{
    public class AcademicRankDB : BaseDB
    {
        private static AcademicRanksList list = null;

        protected override BaseEntity NewEntity()
        {
            return new AcademicRank();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            AcademicRank rank = entity as AcademicRank;
            rank.Id = (int)reader["Id"];
            rank.RankName = reader["RankName"].ToString();
            return rank;
        }

        public AcademicRanksList SelectAll()
        {
            command.CommandText = "SELECT * FROM AcademicRankTBL";
            list = new AcademicRanksList(base.Select());
            return list;
        }

        public static AcademicRank SelectById(int id)
        {
            if (list == null)
            {
                AcademicRankDB db = new AcademicRankDB();
                list = db.SelectAll();
            }
            return list.FirstOrDefault(r => r.Id == id);
        }
    }
}
