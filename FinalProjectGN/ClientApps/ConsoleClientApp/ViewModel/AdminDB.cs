using System;
using System.Collections.Generic;
using Model;

namespace ViewModel
{
    public class AdminDB : PersonDB
    {
        protected override BaseEntity NewEntity()
        {
            return new Admin();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Admin admin = entity as Admin;
            base.CreateModel(admin);

            admin.AppointmentDate = (DateTime)reader["AppointmentDate"];
            admin.Department = reader["Department"].ToString();

            return admin;
        }

        public AdminsList SelectAll()
        {
            command.CommandText = "SELECT *, PersonTBL.Id AS Id FROM (PersonTBL INNER JOIN AdminTBL ON PersonTBL.Id = AdminTBL.Id)";
            return new AdminsList(base.Select());
        }

        public Admin SelectById(int id)
        {
            command.CommandText = $"SELECT *, PersonTBL.Id AS Id FROM (PersonTBL INNER JOIN AdminTBL ON PersonTBL.Id = AdminTBL.Id) " +
                                  $"WHERE PersonTBL.Id = {id}";
            List<BaseEntity> list = base.Select();
            if (list.Count == 1)
                return list[0] as Admin;
            return null;
        }
    }
}
