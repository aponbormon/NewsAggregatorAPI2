using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IRepo<Type, Id, RET>
    {
        RET Create(Type obj);
        List<Type> Read();
        Type Read(Id id);
        RET Update(RET obj);
        RET Delete(RET obj);
        object Get(int id);
        object Get();
        bool Update(article entity);
        bool Delete(int id);
        bool Update(category entity);
        bool Create(user entity);
        bool Update(user entity);
    }
}
