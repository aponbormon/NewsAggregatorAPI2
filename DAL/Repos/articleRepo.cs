using DAL.EF.Tables;
using DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    internal class articleRepo : IRepo<article, int, bool>
    {
        private NewsContext db;

        public articleRepo()
        {
            db = new NewsContext();
        }

        public bool Create(article obj)
        {
            db.Articles.Add(obj);
            return db.SaveChanges() > 0;
        }

        public bool Create(user entity)
        {
            throw new NotImplementedException();
        }

        public bool Delete(int id)
        {
            var ex = db.Articles.Find(id);
            if (ex == null) return false;
            db.Articles.Remove(ex);
            return db.SaveChanges() > 0;
        }

        public bool Delete(bool obj)
        {
            throw new NotImplementedException();
        }

        public List<article> Get()
        {
            return db.Articles.ToList();
        }

        public article Get(int id)
        {
            return db.Articles.Find(id);
        }

        public List<article> Read()
        {
            return db.Articles.ToList();
        }

        public article Read(int id)
        {
            return db.Articles.Find(id);
        }

        public bool Update(article obj)
        {
            var ex = db.Articles.Find(obj.Id);
            if (ex == null) return false;
            db.Entry(ex).CurrentValues.SetValues(obj);
            return db.SaveChanges() > 0;
        }

        public bool Update(bool obj)
        {
            return obj;
        }

        public bool Update(category entity)
        {
            throw new NotImplementedException();
        }

        public bool Update(user entity)
        {
            throw new NotImplementedException();
        }

        object IRepo<article, int, bool>.Get(int id)
        {
            return Get(id);
        }

        object IRepo<article, int, bool>.Get()
        {
            return Get();
        }
    }
}
