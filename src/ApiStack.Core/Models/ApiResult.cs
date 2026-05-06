namespace ApiStack.Core.Models;

public class ApiResult<T>
{
    public T? Data { get; set; }
    public ApiError? Error { get; set; }
    public bool IsSuccess => Error is null;
}
