namespace DynamicPortal.TEST.Contracts;

public sealed class ApiResult<T>
{
    public bool Success { get; set; }

    public string Message { get; set; } = string.Empty;

    public T? Data { get; set; }

    public IReadOnlyList<ApiError> Errors { get; set; } = Array.Empty<ApiError>();

    public int? TotalCount { get; set; }

    public static ApiResult<T> Ok(T? data, string message = "", int? totalCount = null)
    {
        return new ApiResult<T>
        {
            Success = true,
            Message = message,
            Data = data,
            TotalCount = totalCount
        };
    }

    public static ApiResult<T> Fail(string message, params ApiError[] errors)
    {
        return new ApiResult<T>
        {
            Success = false,
            Message = message,
            Errors = errors
        };
    }
}
