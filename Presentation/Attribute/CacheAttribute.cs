using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Primitives;
using ServiceAbstraction.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Attribute
{
    public class CacheAttribute(int Duration=90):ActionFilterAttribute
    {
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            //creat cache key
            string cacheKey = CreateCacheKey(context.HttpContext.Request);
            // search value by cachekey
            ICacheService cacheService=context.HttpContext.RequestServices.GetRequiredService<ICacheService>();
            var cachevalue=await cacheService.GetAsync(cacheKey);
            //return value if is not null
            if(cachevalue is not null)
            {
                context.Result = new ContentResult()
                {
                    Content = cachevalue,
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status200OK
                };
                return;
            }
            //if value is null
            var executecontnt = await next.Invoke();
            //set value 
            if(executecontnt.Result is OkObjectResult result)
            {
               await cacheService.SetAsync(cacheKey, result.Value, TimeSpan.FromSeconds(Duration));
            }
            
            
        }

        private string CreateCacheKey(HttpRequest request)
        {
             StringBuilder cachekey= new StringBuilder();
            cachekey.Append(request.Path + '?');
            foreach (var item in request.Query.OrderBy(p => p.Key)) {
            cachekey.Append($"{item.Key}={item.Value}&");
            
            }
            return cachekey.ToString();
        }
    }
}
