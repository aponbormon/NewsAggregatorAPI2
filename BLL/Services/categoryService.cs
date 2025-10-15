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
    public class categoryService
    {
        public static List<categoryDTO> Get()
        {
            var data = DataAccessFactory.CategoryData().Get();
            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<category, categoryDTO>();
            });
            var mapper = new Mapper(cfg);
            var mapped = mapper.Map<List<categoryDTO>>(data);
            return mapped;
        }

        public static categoryDTO Get(int id)
        {
            var data = DataAccessFactory.CategoryData().Get(id);
            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<category, categoryDTO>();
            });
            var mapper = new Mapper(cfg);
            var mapped = mapper.Map<categoryDTO>(data);
            return mapped;
        }

        public static bool Create(categoryDTO dto)
        {
            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<categoryDTO, category>();
                c.CreateMap<category, categoryDTO>();
            });
            var mapper = new Mapper(cfg);
            var entity = mapper.Map<category>(dto);
            return DataAccessFactory.CategoryData().Create(entity);
        }

        public static bool Update(categoryDTO dto)
        {
            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<categoryDTO, category>();
                c.CreateMap<category, categoryDTO>();
            });
            var mapper = new Mapper(cfg);
            var entity = mapper.Map<category>(dto);
            return DataAccessFactory.CategoryData().Update(entity);
        }

        public static bool Delete(int id)
        {
            return DataAccessFactory.CategoryData().Delete(id);
        }
    }
}
