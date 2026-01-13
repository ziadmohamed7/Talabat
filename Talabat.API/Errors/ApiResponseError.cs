namespace Talabat.Errors;

public class ApiResponseError
{
    public int StatusCode { get; set; }
    public string? Message { get; set; }

    public ApiResponseError(int statusCode , string? message =null)
    {
        StatusCode = statusCode;
        Message = message ?? GetMessageTextUsingStatusCode(statusCode);
    }

    private static string GetMessageTextUsingStatusCode(int statusCode)
    {
        return statusCode switch
        {
            400 => "A bad request, you have made",
            401 => "Authorized, you are not",
            404 => "Resource was not found",
            500 => "Errors are the path to thendark side. Errors lead to anger.",
            _ => null
        };
    }
}