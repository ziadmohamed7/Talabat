using System.Net;
using System.Text.Json;
using Talabat.Errors;

namespace Talabat.Middlewares;


// by convention 
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public ExceptionMiddleware(RequestDelegate next , ILogger<ExceptionMiddleware> logger , IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }
    
    
    

    public async Task InvokeAsync(HttpContext httpContext )
    {
        try
        {
            await _next.Invoke(httpContext);
        }
        catch (Exception e)
        {
            _logger.LogError(e,e.Message);
            
            // header 
            httpContext.Response.ContentType = "application/json";
            httpContext.Response.StatusCode =(int) HttpStatusCode.InternalServerError;
            // generate obj from exception error
            var exception = _env.IsDevelopment()?
                new ApiExceptionError((int) HttpStatusCode.InternalServerError, e.Message,e.StackTrace.ToString())
               : new ApiExceptionError((int)HttpStatusCode.InternalServerError);
            
            // convert exception to json 
            var json = JsonSerializer.Serialize(exception);
            // body using writeAsync
          await  httpContext.Response.WriteAsync(json);
        }
        
        
    }
    
}







