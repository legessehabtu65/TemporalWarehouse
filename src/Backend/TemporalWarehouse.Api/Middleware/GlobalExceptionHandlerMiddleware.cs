using System.Net;
using System.Text.Json;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace TemporalWarehouse.Api.Middleware;

public class GlobalExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

    public GlobalExceptionHandlerMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionHandlerMiddleware> logger)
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
        catch (ValidationException)
        {
            // Let ValidationException propagate to ValidationExceptionMiddleware
            // This middleware should be registered before ValidationExceptionMiddleware
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception occurred");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var isDevelopment = context.RequestServices.GetRequiredService<IWebHostEnvironment>().IsDevelopment();
        
        var (statusCode, errorResponse) = exception switch
        {
            // Duplicate key exceptions (from application layer)
            Application.Common.Exceptions.DuplicateKeyException dupEx => (
                HttpStatusCode.Conflict,
                new ErrorResponse
                {
                    StatusCode = (int)HttpStatusCode.Conflict,
                    Message = dupEx.Message,
                    Type = "DuplicateKey",
                    Details = isDevelopment ? $"Constraint: {dupEx.ConstraintName}, Table: {dupEx.TableName}" : null
                }
            ),
            
            // Database concurrency conflicts
            DbUpdateConcurrencyException => (
                HttpStatusCode.Conflict,
                new ErrorResponse
                {
                    StatusCode = (int)HttpStatusCode.Conflict,
                    Message = "The resource has been modified by another user. Please refresh and try again.",
                    Type = "ConcurrencyConflict"
                }
            ),
            
            // Database update exceptions (fallback for other DB errors)
            DbUpdateException dbEx => HandleDbUpdateException(dbEx, isDevelopment),
            
            // Argument exceptions
            ArgumentException or ArgumentNullException => (
                HttpStatusCode.BadRequest,
                new ErrorResponse
                {
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    Message = exception.Message,
                    Type = "InvalidArgument"
                }
            ),
            
            // Not found exceptions
            KeyNotFoundException or InvalidOperationException when exception.Message.Contains("not found", StringComparison.OrdinalIgnoreCase) => (
                HttpStatusCode.NotFound,
                new ErrorResponse
                {
                    StatusCode = (int)HttpStatusCode.NotFound,
                    Message = exception.Message,
                    Type = "NotFound"
                }
            ),
            
            // Default: Internal Server Error
            _ => (
                HttpStatusCode.InternalServerError,
                new ErrorResponse
                {
                    StatusCode = (int)HttpStatusCode.InternalServerError,
                    Message = "An error occurred while processing your request.",
                    Type = "InternalServerError"
                }
            )
        };

        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json";

        // Include stack trace and details only in development
        if (isDevelopment)
        {
            errorResponse.StackTrace = exception.ToString();
        }

        var json = JsonSerializer.Serialize(errorResponse, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        return context.Response.WriteAsync(json);
    }

    private static (HttpStatusCode StatusCode, ErrorResponse Response) HandleDbUpdateException(DbUpdateException dbEx, bool isDevelopment)
    {
        // Check if it's a PostgreSQL error
        if (dbEx.InnerException is PostgresException pgEx)
        {
            // PostgreSQL foreign key constraint violation (23503)
            if (pgEx.SqlState == "23503")
            {
                return (
                    HttpStatusCode.BadRequest,
                    new ErrorResponse
                    {
                        StatusCode = (int)HttpStatusCode.BadRequest,
                        Message = "The operation violates a foreign key constraint. Please check that all referenced records exist.",
                        Type = "ForeignKeyViolation",
                        Details = isDevelopment ? $"Constraint: {pgEx.ConstraintName}" : null
                    }
                );
            }
            
            // PostgreSQL check constraint violation (23514)
            if (pgEx.SqlState == "23514")
            {
                return (
                    HttpStatusCode.BadRequest,
                    new ErrorResponse
                    {
                        StatusCode = (int)HttpStatusCode.BadRequest,
                        Message = "The operation violates a data constraint. Please check your input values.",
                        Type = "CheckConstraintViolation",
                        Details = isDevelopment ? $"Constraint: {pgEx.ConstraintName}" : null
                    }
                );
            }
        }

        // Generic database error
        return (
            HttpStatusCode.BadRequest,
            new ErrorResponse
            {
                StatusCode = (int)HttpStatusCode.BadRequest,
                Message = "A database error occurred while processing your request.",
                Type = "DatabaseError",
                Details = isDevelopment ? dbEx.InnerException?.Message : null
            }
        );
    }

    private class ErrorResponse
    {
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string? Details { get; set; }
        public string? StackTrace { get; set; }
    }
}

