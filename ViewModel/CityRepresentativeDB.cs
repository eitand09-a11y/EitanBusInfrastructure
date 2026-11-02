    using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EitanBusInfrastructure;
using System.Data.OleDb;

namespace ViewModel
{
    public class CityRepresentativeDB : ProfileDB
    {
        public CityRepresentativeList SelectAll()
        {
            command.CommandText = $"SELECT        Profile.ID, Profile.first_name, Profile.last_name, Profile.phone_number, Profile.email, Profile.pass, Profile.is_active, Profile.city\r\nFROM            (CityRepresentative INNER JOIN\r\n                         Profile ON CityRepresentative.ID = Profile.ID)";
            CityRepresentativeList cityRepresentativeList = new CityRepresentativeList(base.Select());
            return cityRepresentativeList;
        }

        public override BaseEntity NewEntity()
        {
            return new CityRepresentative();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            CityRepresentative cr = entity as CityRepresentative;
            base.CreateModel(entity);
            return entity;
        }

        public static CityRepresentativeList list;

        public static CityRepresentative SelectById(int id)
        {
            CityRepresentativeDB db = new CityRepresentativeDB();
            list = db.SelectAll();

            CityRepresentative cr = list.Find(item => item.Id == id);
            return cr;
        }

        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            CityRepresentative cr = entity as CityRepresentative;
            if (cr != null)
            {
                string sqlStr = $"DELETE FROM CityRepresentative WHERE ID=@id";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@id", cr.Id));
            }
        }

        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            CityRepresentative cr = entity as CityRepresentative;
            if (cr != null)
            {
                string sqlStr = "INSERT INTO CityRepresentative (ID) VALUES (@id)";
                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@id", cr.Id));
            }
        }

        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            CityRepresentative cr = entity as CityRepresentative;
            if (cr != null)
            {
                string sqlStr = "UPDATE CityRepresentative SET [ID]=@id " +
                    "WHERE ID=@id";
                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@id", cr.Id));
            }
        }

        public override void Update(BaseEntity entity)
        {
            CityRepresentative cityRepresentative = entity as CityRepresentative;
            if (cityRepresentative != null)
            {
                updated.Add(new ChangeEntity(this.CreateUpdatedSQL, entity));
                updated.Add(new ChangeEntity(base.CreateUpdatedSQL, entity));
            }
        }

        public override void Insert(BaseEntity entity)
        {
            BaseEntity reqEntity = this.NewEntity();
            if (entity != null && entity.GetType() == reqEntity.GetType())
            {
                inserted.Add(new ChangeEntity(base.CreateInsertdSQL, entity));
                inserted.Add(new ChangeEntity(this.CreateInsertdSQL, entity));
            }
        }

        public override void Delete(BaseEntity entity)
        {
            BaseEntity reqEntity = this.NewEntity();
            if (entity != null && entity.GetType() == reqEntity.GetType())
            {
                deleted.Add(new ChangeEntity(this.CreateDeletedSQL, entity));
                deleted.Add(new ChangeEntity(base.CreateDeletedSQL, entity));
            }
        }
    }
}
