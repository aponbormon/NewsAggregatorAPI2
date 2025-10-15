using BLL.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace NewsAggregatorAPI2.Controllers
{
    public class userController : ApiController
    {
        [HttpGet]
        [Route("api/user")]
        public HttpResponseMessage user()
        {
            try
            {
                var data = userService.Get();
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { Message = ex.Message });
            }
           

        }
        [HttpGet]
        [Route("api/user/{id}")]
        public HttpResponseMessage user(int id)
        {
            try
            {
                var data = userService.Get();
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { Message = ex.Message });
            }

        }
        [HttpGet]
        [Route("api/user/{id}/articles")]
        public HttpResponseMessage userarticle(int id)
        {
            try
            {
                var data = userService.GetwithArticles(id);
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { Message = ex.Message });
            }
        }

    }
}
