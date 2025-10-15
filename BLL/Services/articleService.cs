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
    public class articleService
    {
        public static List<articleDTO> Get()
        {
            var data = DataAccessFactory.ArticleData().Get();
            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<article, articleDTO>();
            });
            var mapper = new Mapper(cfg);
            var mapped = mapper.Map<List<articleDTO>>(data);
            return mapped;
        }

        public static articleDTO Get(int id)
        {
            var data = DataAccessFactory.ArticleData().Get(id);
            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<article, articleDTO>();
            });
            var mapper = new Mapper(cfg);
            var mapped = mapper.Map<articleDTO>(data);
            return mapped;
        }

        public static bool Create(articleDTO dto)
        {
            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<articleDTO, article>();
                c.CreateMap<article, articleDTO>();
            });
            var mapper = new Mapper(cfg);
            var entity = mapper.Map<article>(dto);
            return DataAccessFactory.ArticleData().Create(entity);
        }

        public static bool Update(articleDTO dto)
        {
            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<articleDTO, article>();
                c.CreateMap<article, articleDTO>();
            });
            var mapper = new Mapper(cfg);
            var entity = mapper.Map<article>(dto);
            return DataAccessFactory.ArticleData().Update(entity);
        }

        public static bool Delete(int id)
        {
            return DataAccessFactory.ArticleData().Delete(id);
        }
    }
}
