using BLL.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace NewsAggregatorAPI2.Controllers
{
    public class categoryController : ApiController
    {
        [HttpGet]
        [Route("api/category")]
        public HttpResponseMessage category()
        {
            try
            {
                var data = categoryService.Get();
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { Message = ex.Message });
            }
        }
    }
}
