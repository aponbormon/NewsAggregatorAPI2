using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    public class articleDTO
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Summary { get; set; }
        public string Content { get; set; }
        public string Url { get; set; }
        public int UserId { get; set; }
        public virtual user User { get; set; }
        public DateTime PublishedAt { get; set; }
        public int SourceId { get; set; }
        public int CategoryId { get; set; }
    }
}
