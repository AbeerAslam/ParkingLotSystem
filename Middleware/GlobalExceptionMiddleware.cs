using Microsoft.AspNetCore.Mvc;
using ParkingLotSystem.Exceptions;

namespace ParkingLotSystem.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public GlobalExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            var code = ex switch
            {
                TicketNotFoundException       => StatusCodes.Status404NotFound,
                NoAvailableSpotException      => StatusCodes.Status409Conflict,
                TicketAlreadyClosedException  => StatusCodes.Status400BadRequest,
                InvalidVehicleTypeException   => StatusCodes.Status400BadRequest,
                InvalidFeeTypeException       => StatusCodes.Status400BadRequest,
                InvalidOperationException     => StatusCodes.Status400BadRequest,
                _                             => StatusCodes.Status500InternalServerError
            };

            context.Response.StatusCode = code;

            await context.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Status = code,
                Title = ex.Message
            });
        }
    }
}