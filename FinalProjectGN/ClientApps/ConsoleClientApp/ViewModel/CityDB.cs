using System.Linq;
using Model;

namespace ViewModel
{
    public class CityDB : BaseDB
    {
        private static CitiesList list = null; // שמירה בזיכרון למניעת פניות חוזרות ל-DB

        protected override BaseEntity NewEntity()
        {
            return new City();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            City city = entity as City;
            city.Id = (int)reader["Id"];
            city.CityName = reader["CityName"].ToString();
            return city;
        }

        public CitiesList SelectAll()
        {
            command.CommandText = "SELECT * FROM CityTBL";
            list = new CitiesList(base.Select());
            return list;
        }

        public static City SelectById(int id)
        {
            if (list == null)
            {
                CityDB db = new CityDB();
                list = db.SelectAll();
            }
            return list.FirstOrDefault(c => c.Id == id);
        }
    }
}
