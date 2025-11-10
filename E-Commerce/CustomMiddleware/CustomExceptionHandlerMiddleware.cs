using Domain.Exceptions;
using Domain.Identity_Module;
using E_Commerce.Extations;
using Microsoft.AspNetCore.Http;
using Shared.ErrorModels;
using System.Net;
using System.Text.Json;

namespace E_Commerce.CustomMiddleware
{
    public class CustomExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<CustomExceptionHandlerMiddleware> _logger;
        private readonly IHostEnvironment _env;

        public CustomExceptionHandlerMiddleware(RequestDelegate next, ILogger<CustomExceptionHandlerMiddleware> logger, IHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;
        }
        private static async Task HandleNotFoundEndPointAsync(HttpContext context,Exception ex)
        {
            if (context.Response.StatusCode == StatusCodes.Status404NotFound)
            {
                var Response = new ErrorToReturn()
                {
                    ErrorMessage = ex.Message
                };
                Response.StatusCode = ex switch
                {
                    NotFoundExecption => StatusCodes.Status404NotFound,
                    UnauthorizedException => StatusCodes.Status401Unauthorized,
                    BadRequestException badRequestException=> GetBadRequestErrors(badRequestException,Response),
                    _ => StatusCodes.Status500InternalServerError
                };
                await context.Response.WriteAsJsonAsync(Response);
            }
        }

        private static int GetBadRequestErrors(BadRequestException badRequestException, ErrorToReturn response)
        {
            response.ErrorMessage = string.Join(", ", badRequestException.Errors);
            return StatusCodes.Status400BadRequest;
        }

        public async Task CreateTokenAsync(ApplicationUser User)
        {

        }
    }
}