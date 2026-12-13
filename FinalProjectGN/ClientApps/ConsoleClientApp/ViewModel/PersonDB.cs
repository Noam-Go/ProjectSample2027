using System;
using Model;

namespace ViewModel
{
    public abstract class PersonDB : BaseDB
    {
        // ממלאת את כל השדות המשותפים מטבלת PersonTBL
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Person person = entity as Person;
            person.Id = (int)reader["Id"];
            person.FirstName = reader["FirstName"].ToString();
            person.LastName = reader["LastName"].ToString();
            person.Phone = reader["Phone"].ToString();
            person.Birthday = (DateTime)reader["Birthday"];
            person.CreateAt = (DateTime)reader["CreateAt"];
            person.PhotoFileName = reader["PhotoFileName"].ToString();
            person.Street = reader["Street"].ToString();
            person.HouseNumber = (int)reader["HouseNumber"];
            person.ZipCode = reader["ZipCode"] != DBNull.Value ? reader["ZipCode"].ToString() : null;

            int cityId = (int)reader["CityId"];
            person.City = CityDB.SelectById(cityId);

            return person;
        }
    }
}
