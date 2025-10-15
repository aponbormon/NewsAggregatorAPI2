using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class NewsContext : DbContext
    {
        public DbSet<user> Users { get; set; }
        public DbSet<category> Categories { get; set; }
        public DbSet<article> Articles { get; set; }
    }
}
