using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    public class userarticleDTO : userDTO
    {
        public List<articleDTO> articles { get; set; }
        public userarticleDTO()
        {
            articles = new List<articleDTO>();
        }
    }
}
