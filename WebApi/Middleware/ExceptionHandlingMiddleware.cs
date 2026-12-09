using Microsoft.AspNetCore.Mvc;
using Application.Exceptions;
using FluentValidation;


namespace WebApi.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (ValidationException ex)
            {
                var greske = ex.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

                var problem = new ValidationProblemDetails(greske)
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Greška validacije",
                    Instance = context.Request.Path
                };
                await Posalji(context, problem);
            }
            catch (PoslovnoPraviloException ex)
            {
                await Posalji(context, new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Poslovno pravilo prekršeno",
                    Detail = ex.Message,
                    Instance = context.Request.Path
                });
            }
            catch (NotFoundException ex)
            {
                await Posalji(context, new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Nije pronađeno",
                    Detail = ex.Message,
                    Instance = context.Request.Path
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Neočekivana greška");
                await Posalji(context, new ProblemDetails
                {
                    Status = StatusCodes.Status500InternalServerError,
                    Title = "Greška na serveru",
                    Detail = "Došlo je do neočekivane greške.",
                    Instance = context.Request.Path
                });
            }
        }

        private static async Task Posalji(HttpContext context, ProblemDetails problem)
        {
            context.Response.StatusCode = problem.Status ?? StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(
                problem, options: null, contentType: "application/problem+json");
        }
    }
}
