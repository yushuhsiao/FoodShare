using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Net;

namespace FoodShare.Services
{
    public class HttpStatusCodeException : Exception
    {
        public HttpStatusCode Code { get; private set; }

        public HttpStatusCodeException(HttpStatusCode code, string message = null)
            : base(message)
        {
            this.Code = code;
        }
    }

    public class HttpStatusCodeFilter : IActionFilter, IExceptionFilter
    {
        void IActionFilter.OnActionExecuted(ActionExecutedContext context)
        {
        }

        void IActionFilter.OnActionExecuting(ActionExecutingContext context)
        {
        }

        void IExceptionFilter.OnException(ExceptionContext context)
        {
            if (context.Exception is HttpStatusCodeException ex)
                context.Result = new StatusCodeResult((int)ex.Code);
            else
                context.Result = new StatusCodeResult(500);
        }
    }
}