namespace DAL.Migrations
{
    using DAL.EF.Tables;
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<DAL.NewsContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
            
        }

        protected override void Seed(DAL.NewsContext context)
        {
            Random random = new Random();

            for (int i = 1; i <= 5; i++)
            {
                context.Users.AddOrUpdate(u => u.Uname,
                    new user
                    {
                        Uname = "user" + i,
                        Pass = "1234"
                    });
            }
            context.SaveChanges();
            string[] categories = { "Technology", "Sports", "Health", "Politics" };
            foreach (var cat in categories)
            {
                context.Categories.AddOrUpdate(c => c.Name,
                    new category
                    {
                        Name = cat
                    });
            }
            context.SaveChanges();
            var cats = context.Categories.ToList();
            var users = context.Users.ToList();
            for (int i = 1; i <= 20; i++)
            {
                context.Articles.AddOrUpdate(a => a.Title,
                    new article
                    {
                        Title = "Article Title " + i,
                        Summary = "This is summary for article " + i,
                        Content = "This is content for article " + i,
                        Url = "https://news.com/article" + i,
                        PublishedAt = DateTime.Now.AddMinutes(-random.Next(0, 1000)),
                        CategoryId = cats[random.Next(cats.Count)].Id,
                        UserId = users[random.Next(users.Count)].Id
                    });
            }
            context.SaveChanges();

        }
    }
}
