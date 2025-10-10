
namespace SoundBoard.BussinessObject.DataType;

public class ServiceResponse<T>: TResponse
{
    public T? Data { get; set; }
    public bool Success { get; set; } = true;
    public string? Message { get; set; } = string.Empty;
    public ErrorType? Error { get; set; } = ErrorType.Good;
}
