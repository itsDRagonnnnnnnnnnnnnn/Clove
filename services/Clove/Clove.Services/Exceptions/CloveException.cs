namespace Clove.Services.Exceptions;

public class CloveException : System.Exception
{
    public const int NotFound = 404;
    public const int BadRequest = 400;
    public const int Forbidden = 403;
    public const int InternalServerError = 500;
    
    public int statusCode { get; set; }
    public int errorCode { get; set; }
    public string errorMessage { get; set; }
    
    public CloveException(int statusCode, int errorCode, string message) : base("Clove Exception: " + statusCode + "\n" + errorCode + ": " + message)
    {
        this.errorCode = errorCode;
        this.errorMessage = message;
        this.statusCode = statusCode;
    }
}