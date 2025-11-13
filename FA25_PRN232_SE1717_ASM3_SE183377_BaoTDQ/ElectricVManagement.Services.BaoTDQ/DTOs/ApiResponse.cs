using ElectricVManagement.Repositories.BaoTDQ.Models.ModelsExtensions;
using System.Text.Json.Serialization;

namespace ElectricVManagement.Services.BaoTDQ.DTOs
{
    // Base API Response class
    public class ApiResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int StatusCode { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string? Error { get; set; }

        // Success response factory methods
        public static ApiResponse SuccessResponse(string message = "Operation successful", int statusCode = 200)
        {
            return new ApiResponse
            {
                Success = true,
                Message = message,
                StatusCode = statusCode
            };
        }

        // Error response factory methods
        public static ApiResponse ErrorResponse(string message, int statusCode = 500, string? error = null)
        {
            return new ApiResponse
            {
                Success = false,
                Message = message,
                StatusCode = statusCode,
                Error = error
            };
        }

        public static ApiResponse NotFoundResponse(string message = "Resource not found")
        {
            return ErrorResponse(message, 404);
        }

        public static ApiResponse BadRequestResponse(string message = "Invalid request")
        {
            return ErrorResponse(message, 400);
        }

        public static ApiResponse UnauthorizedResponse(string message = "Unauthorized access")
        {
            return ErrorResponse(message, 401);
        }
    }

    // Generic API Response class with data
    public class ApiResponse<T> : ApiResponse
    {
        public T? Data { get; set; }

        // Success response with data factory methods
        public static ApiResponse<T> SuccessResponse(T data, string message = "Operation successful", int statusCode = 200)
        {
            return new ApiResponse<T>
            {
                Success = true,
                Message = message,
                StatusCode = statusCode,
                Data = data
            };
        }

        // Error response factory methods (inherit from base but return typed version)
        public new static ApiResponse<T> ErrorResponse(string message, int statusCode = 500, string? error = null)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                StatusCode = statusCode,
                Error = error,
                Data = default(T)
            };
        }

        public new static ApiResponse<T> NotFoundResponse(string message = "Resource not found")
        {
            return ErrorResponse(message, 404);
        }

        public new static ApiResponse<T> BadRequestResponse(string message = "Invalid request")
        {
            return ErrorResponse(message, 400);
        }

        public new static ApiResponse<T> UnauthorizedResponse(string message = "Unauthorized access")
        {
            return ErrorResponse(message, 401);
        }
    }

    // Paginated API Response class
    //public class PaginatedApiResponse<T> : ApiResponse<IEnumerable<T>>
    //{
    //    public int CurrentPage { get; set; }
    //    public int PageSize { get; set; }
    //    public int TotalItems { get; set; }
    //    public int TotalPages { get; set; }
    //    public bool HasNextPage => CurrentPage < TotalPages;
    //    public bool HasPreviousPage => CurrentPage > 1;

    //    public static PaginatedApiResponse<T> SuccessResponse(
    //        IEnumerable<T> data,
    //        int currentPage,
    //        int pageSize,
    //        int totalItems,
    //        string message = "Operation successful")
    //    {
    //        var totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

    //        return new PaginatedApiResponse<T>
    //        {
    //            Success = true,
    //            Message = message,
    //            StatusCode = 200,
    //            Data = data,
    //            CurrentPage = currentPage,
    //            PageSize = pageSize,
    //            TotalItems = totalItems,
    //            TotalPages = totalPages
    //        };
    //    }

    //    public static PaginatedApiResponse<T> SuccessResponse(
    //        PaginationResult<T> paginationResult,
    //        string message = "Operation successful")
    //    {
    //        return new PaginatedApiResponse<T>
    //        {
    //            Success = true,
    //            Message = message,
    //            StatusCode = 200,
    //            Data = paginationResult.Items,
    //            CurrentPage = paginationResult.CurrentPage,
    //            PageSize = paginationResult.PageSize,
    //            TotalItems = paginationResult.TotalItems,
    //            TotalPages = paginationResult.TotalPages
    //        };
    //    }
    //}
}