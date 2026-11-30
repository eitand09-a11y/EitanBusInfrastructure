using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EitanBusInfrastructure;
using System.Data.OleDb;

namespace ViewModel
{
    public class ProfileDB : BaseDB
    {
        public ProfileList SelectAll()
        {
            command.CommandText = $"SELECT * FROM Profile";
            ProfileList profileList = new ProfileList(base.Select());
            return profileList;
        }

        public override BaseEntity NewEntity()
        {
            return new Profile();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Profile p = entity as Profile;
            p.First_name = reader["first_name"].ToString();
            p.Last_name = reader["last_name"].ToString();
            p.Phone_number = reader["phone_number"].ToString();
            p.Email = reader["email"].ToString();
            p.Pass = reader["pass"].ToString();
            p.Is_active = Convert.ToBoolean(reader["is_active"].ToString());
            p.City = CitiesDB.SelectById((int)reader["city"]);
            base.CreateModel(entity);
            return entity;
        }

        public static ProfileList list;

        public static Profile SelectById(int id)
        {
            ProfileDB db = new ProfileDB();
            list = db.SelectAll();

            Profile p = list.Find(item => item.Id == id);
            return p;
        }

        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Profile p = entity as Profile;
            if (p != null)
            {
                string sqlStr = $"DELETE FROM Profile WHERE ID=@id";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@id", p.Id));
            }
        }

        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Profile p = entity as Profile;
            if (p != null)
            {
                string sqlStr = "INSERT INTO Profile ([first_name],[last_name],[phone_number],[email],[pass],[is_active],[city]) " +
                    "VALUES (@firstName,@lastName,@phone_number,@email,@pass,@isActive,@city)";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@firstName", p.First_name));
                command.Parameters.Add(new OleDbParameter("@lastName", p.Last_name));
                command.Parameters.Add(new OleDbParameter("@phone_number", p.Phone_number));
                command.Parameters.Add(new OleDbParameter("@email", p.Email));
                command.Parameters.Add(new OleDbParameter("@pass", p.Pass));
                command.Parameters.Add(new OleDbParameter("@isActive", p.Is_active));
                command.Parameters.Add(new OleDbParameter("@city", p.City.Id));
            }
        }

        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Profile p = entity as Profile;
            if (p != null)
            {
                string sqlStr = "UPDATE Profile SET [first_name]=@firstName, [last_name]=@lastName, [phone_number]=@phone_number, [email]=@email, [pass]=@pass, [is_active]=@isActive, [city]=@city " +
                    "WHERE ID=@id";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@firstName", p.First_name));
                command.Parameters.Add(new OleDbParameter("@lastName", p.Last_name));
                command.Parameters.Add(new OleDbParameter("@phone_number", p.Phone_number));
                command.Parameters.Add(new OleDbParameter("@email", p.Email));
                command.Parameters.Add(new OleDbParameter("@pass", p.Pass));
                command.Parameters.Add(new OleDbParameter("@isActive", p.Is_active));
                command.Parameters.Add(new OleDbParameter("@city", p.City.Id));
                command.Parameters.Add(new OleDbParameter("@id", p.Id));
            }
        }
    }
}
