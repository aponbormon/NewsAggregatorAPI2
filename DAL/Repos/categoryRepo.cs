using DAL.EF.Tables;
using DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    internal class categoryRepo : IRepo<category, int, bool>
    {
        private NewsContext db;
        public bool Create(category obj)
        {
            db.Categories.Add(obj);
            return db.SaveChanges() > 0;
        }

        public bool Create(user entity)
        {
            throw new NotImplementedException();
        }

        public bool Delete(bool obj)
        {
            var ex = db.Categories.Find();
            if (ex == null) return false;
            db.Categories.Remove(ex);
            return db.SaveChanges() > 0;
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

        public List<category> Read()
        {
            return db.Categories.ToList();
        }

        public category Read(int id)
        {
            return db.Categories.Find(id);
        }

        public bool Update(bool obj)
        {
            var ex = db.Categories.Find(obj);
            if (ex == null) return false;
            db.Entry(ex).CurrentValues.SetValues(obj);
            return db.SaveChanges() > 0;
        }

        public bool Update(article entity)
        {
            throw new NotImplementedException();
        }

        public bool Update(category entity)
        {
            throw new NotImplementedException();
        }

        public bool Update(user entity)
        {
            throw new NotImplementedException();
        }
    }
}
