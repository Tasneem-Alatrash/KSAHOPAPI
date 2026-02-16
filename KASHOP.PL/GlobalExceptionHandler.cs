using System;
using KASHOP.DAL.DTO.Response;
using Microsoft.AspNetCore.Diagnostics;

namespace KASHOP.PL;

public class GlobalExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext Context, Exception exception, CancellationToken cancellationToken)
    {
        var ErrorDetails = new ErrorDetails()
            {
                StatusCode = StatusCodes.Status500InternalServerError,
                Message = exception.Message,
                
            }; 
            Context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await Context.Response.WriteAsJsonAsync(ErrorDetails);
        return true;
    }
}
