using DAL.EF.Tables;
using DAL.Interfaces;
using DAL.Repos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public static class DataAccessFactory
    {
        public static IRepo<user, int, user> UserData()
        {
            return new UserRepo();

        }

       

        public static IRepo<category, int, bool> CategoryData()
        {
            return new categoryRepo();
        }


        public static IRepo<article, int, bool> ArticleData()
        {
            return new articleRepo();
        }

    }
}
