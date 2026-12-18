namespace SeaBattle.Logic.Models;

/// <summary>
/// Результат операції сервісу: або значення, або повідомлення про помилку для користувача.
/// </summary>
public class OperationResult<T>
{
    private OperationResult(bool isSuccess, T? value, string message)
    {
        IsSuccess = isSuccess;
        Value = value;
        Message = message;
    }

    public bool IsSuccess { get; }

    public T? Value { get; }

    public string Message { get; }

    public static OperationResult<T> Success(T value, string message = "")
    {
        return new OperationResult<T>(true, value, message);
    }

    public static OperationResult<T> Failure(string message)
    {
        return new OperationResult<T>(false, default, message);
    }
}
