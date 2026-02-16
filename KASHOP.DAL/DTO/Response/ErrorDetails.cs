using System;

namespace KASHOP.DAL.DTO.Response;

public class ErrorDetails
{
    public int StatusCode { get; set; }
    public string Message { get; set; }
    public string StackTrace { get; set; }
}
