namespace ProductsApi.Common
{
    /// <summary>
    /// Standard response envelope returned by every endpoint so clients
    /// can rely on one consistent shape.
    /// </summary>
    /// <typeparam name="T">The type of the payload being returned.</typeparam>
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public T? Data { get; set; }
        public List<string>? Errors { get; set; }

        public static ApiResponse<T> Ok(T data, string? message = null) => new()
        {
            Success = true,
            Data = data,
            Message = message
        };

        public static ApiResponse<T> Fail(string message, List<string>? errors = null) => new()
        {
            Success = false,
            Message = message,
            Errors = errors
        };
    }
}
