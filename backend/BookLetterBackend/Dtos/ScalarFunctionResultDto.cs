namespace BookLetterBackend.Dtos;

/// <summary>
/// Результат скалярної функції бази даних разом з параметрами виклику.
/// </summary>
/// <typeparam name="TValue">Тип значення, яке повертає функція.</typeparam>
public record ScalarFunctionResultDto<TValue>(
    string FunctionName,
    IReadOnlyDictionary<string, object?> Parameters,
    TValue Value);
