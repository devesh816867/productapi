namespace ProductApi.Exceptions
{
    public class ApiException : Exception
    {
        public int StatusCode { get; }
        public ApiException(String message, int statusCode) : base(message)
        {
            StatusCode = statusCode;
        }
    }
}
