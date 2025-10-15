using AutoMapper;
using BLL.DTOs;
using DAL;
using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class userService
    {
        public static List<userDTO> Get()
        {
            var data = DataAccessFactory.UserData().Read();
            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<user, userDTO>();
            });
            var mapper = new Mapper(cfg);
            var mapped = mapper.Map<List<userDTO>>(data);
            return mapped;
        }
        public static userDTO Get(int id)
        {
            var data = DataAccessFactory.UserData().Get(id);

            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<user, userDTO>();
            });

            var mapper = new Mapper(cfg);
            var mapped = mapper.Map<userDTO>(data);
            return mapped;
        }
        public static userarticleDTO GetwithArticles(int id)
        {
            var data = DataAccessFactory.UserData().Get(id);

            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<user, userarticleDTO>();
                c.CreateMap<article, articleDTO>();

            });
            var mapper = new Mapper(cfg);
            var mapped = mapper.Map<userarticleDTO>(data);
            return mapped;
        }
        public static bool Create(userDTO dto)
        {
            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<userDTO, user>();
                c.CreateMap<user, userDTO>();
            });
            var mapper = new Mapper(cfg);
            var entity = mapper.Map<user>(dto);
            return DataAccessFactory.ArticleData().Create(entity);
        }

        public static bool Update(userDTO dto)
        {
            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<userDTO, user>();
                c.CreateMap<user, userDTO>();
            });
            var mapper = new Mapper(cfg);
            var entity = mapper.Map<user>(dto);
            return DataAccessFactory.ArticleData().Update(entity);
        }

        public static bool Delete(int id)
        {
            return DataAccessFactory.ArticleData().Delete(id);
        }
    }
}
