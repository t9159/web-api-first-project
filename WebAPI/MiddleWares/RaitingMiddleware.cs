using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Entities;
using Services;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.MiddleWares
{
    // You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
    public class RaitingMiddleware
    {
        private readonly RequestDelegate _next;

        public RaitingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public Task Invoke(HttpContext httpContext, IRatingService ratingService)
        {
            Rating rating = new Rating();
            rating.Host = httpContext.Request.Host.ToString();
            rating.Method = httpContext.Request.Method;
            rating.Path = httpContext.Request.Path;
            rating.Referer = httpContext.Request.Headers.Referer;
            rating.UserAgent = httpContext.Request.Headers.UserAgent;
            rating.RecordDate = DateTime.Now;
            int rowAffected = ratingService.AddRating(rating);
            if (rowAffected < 1)
                throw new Exception("Adding rating failed");
            return _next(httpContext);
        }
    }

    // Extension method used to add the middleware to the HTTP request pipeline.
    public static class RaitingMiddlewareExtensions
    {
        public static IApplicationBuilder UseRaitingMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<RaitingMiddleware>();
        }
    }
}
