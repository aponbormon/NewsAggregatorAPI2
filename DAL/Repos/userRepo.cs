using DAL.EF.Tables;
using DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    internal class UserRepo : IRepo<user, int, user>
    {
        private NewsContext db;
        private object[] id;

        public UserRepo()
        {
            db = new NewsContext();
        }
        public user Create(user obj)
        {
            db.Users.Add(obj);
            db.SaveChanges();
            return obj;
        }

        public user Delete(user obj)
        {
            var ex = db.Users.Find(id);
            if (ex == null) return obj;
            db.Users.Remove(ex);
            db.SaveChanges();
            return obj;
        }

        public bool Delete(int id)
        {
            throw new NotImplementedException();
        }

        public object Get(int id)
        {
            throw new NotImplementedException();
        }

        public object Get()
        {
            throw new NotImplementedException();
        }

        public List<user> Read()
        {
            return db.Users.ToList();
        }

        public user Read(string id)
        {
            return db.Users.Find(id);
        }

        public user Read(int id)
        {
            throw new NotImplementedException();
        }

        public user Update(user obj)
        {
            var ex = db.Users.Find(obj.Id);
            if (ex == null) return null;
            db.Entry(ex).CurrentValues.SetValues(obj);
            db.SaveChanges();
            return obj;
        }

        public bool Update(article entity)
        {
            throw new NotImplementedException();
        }

        public bool Update(category entity)
        {
            throw new NotImplementedException();
        }

        bool IRepo<user, int, user>.Create(user entity)
        {
            throw new NotImplementedException();
        }

        bool IRepo<user, int, user>.Update(user entity)
        {
            throw new NotImplementedException();
        }
    }
}
