using System.Reflection.Metadata.Ecma335;

namespace Talabat.Api.Errors
{
    public class ApiResponse
    {
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public ApiResponse(int statuscode, string message = null)
        {
            StatusCode = statuscode;
            Message = message ?? GetDefaultMessageForStatusCode(StatusCode);

        }

        private string GetDefaultMessageForStatusCode(int statusCode)
             => statusCode switch
             {
                 400 => "A Bad Request, You Have Made",
                 401 => "Authorized, You Are Not",
                 404 => "Resource was not found",
                 500 => "Server Error",
                 _ => null
             };
    }
}
