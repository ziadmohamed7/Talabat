namespace Talabat.Errors;

public class ApiValidationErrorResponse : ApiResponseError
{
    public IEnumerable<string> Errors { get; set; }

    public ApiValidationErrorResponse() : base(400)
    {
        Errors = new List<string>();
    }
}