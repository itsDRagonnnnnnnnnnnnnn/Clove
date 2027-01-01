using System.Net;

namespace Clove.Exceptions
{
    public interface IHttpException
    {
        public HttpStatusCode statusCode { get; }
        public IEnumerable<ExceptionEntry> errors { get; }
    }
}

