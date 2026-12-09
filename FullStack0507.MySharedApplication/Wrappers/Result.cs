using System.Net;

namespace FullStack0507.MySharedApplication.Wrappers;

public record Error(string Code, string Message)
{
    //Best practise: make it readonly
    public static readonly Error None = new(string.Empty, string.Empty);
    public static readonly Error NullValue = new("Error.NullValue", "A null value was encountered.");
    public static readonly Error UserInavlid = new("Error.UserInValid", "Invalid usename!");
    public static readonly Error InValidPrice = new("Error.InValidPrice", "InValidPrice!");

    //Product use cases
    public static readonly Error ProductNotFound = new("Error.Product.NotFound", "محصولی با این شناسه یافت نشد.");
    public static readonly Error ProductAlreadyExists = new("Error.Product.AlreadyExists", "محصولی با این بارکد قبلا ثبت شده است.");
    public static readonly Error ProductInvalidName = new("Error.Product.InvalidName", "لطفا نام محصول را به صورت صحیح وارد نمایید.");
    public static readonly Error ProductInvalidDescription = new("Error.Product.InvalidDescription", "لطفا توضیحات محصول را به صورت صحیح وارد نمایید.");
    public static readonly Error ProductInvalidBarcode = new("Error.Product.InvalidBarcode", "لطفا بارکد را به صورت صحیح وارد نمایید.");
}

public class Result
{

    //propertries
    public bool IsSuccess { get; init; }
    public bool IsFailure => !IsSuccess;
    public string? Message { get; set; }
    public HttpStatusCode Status { get; init; }
    public Error? Error { get; init; }

    protected Result(bool isSuccess, Error? error, HttpStatusCode status = HttpStatusCode.OK, string? message = null)
    {
        if (isSuccess && error != null && error != Error.None)
            throw new InvalidOperationException("Success result must not have an error.");

        if (!isSuccess && (error is null || error == Error.None))
            throw new InvalidOperationException("Failure result must include an error.");

        IsSuccess = isSuccess;
        Error = error;
        Status = status;
        Message = message;
    }

    //Methods
    public static Result Success(HttpStatusCode status = HttpStatusCode.OK, string? message = null) =>
           new(true, Error.None, status, message);

    public static Result Failure(Error error, HttpStatusCode status = HttpStatusCode.InternalServerError, string? message = null) =>
        new(false, error, status, message);

    public static Result<T> Success<T>(T data, HttpStatusCode status = HttpStatusCode.OK, string? message = null) =>
        new(data, true, null, status, message);

    public static Result<T> Failure<T>(Error error, HttpStatusCode status = HttpStatusCode.InternalServerError, string? message = null) =>
        new(default, false, error, status, message);

    public static Result<T> Create<T>(T? value) =>
        value is not null
            ? Success(value)
            : Failure<T>(Error.NullValue);

    public override string ToString() =>
        IsSuccess ? "Success" : $"Failure: {Error?.Code} - {Error?.Message}";
}



public class Result<T> : Result
{
    public T? Data { get; init; }


    internal Result(T? data, bool isSuccess, Error? error, HttpStatusCode status = HttpStatusCode.OK, string? message = null)
        : base(isSuccess, error, status, message)
    {
        Data = data;
    }

    /// <summary>
    /// The Match method in the Result<T> class is inspired by functional programming (especially from languages like F# or Rust), 
    /// and it's used to handle success and failure paths in a clean, declarative way 
    /// — without using if/else 
    /// - or try/catch blocks.
    /// </summary>
    /// <typeparam name="TResult"></typeparam>
    /// <param name="onSuccess"></param>
    /// <param name="onFailure"></param>
    /// <returns></returns>
    public TResult Match<TResult>(Func<T, TResult> onSuccess, Func<Error, TResult> onFailure) =>
        IsSuccess ? onSuccess(Data!) : onFailure(Error!);
}

/// <summary>
/// Wrapper for a page of data (GetAllProducts and every other list query),
/// so the pagination metadata travels inside the same <see cref="Result{T}"/> envelope.
/// </summary>
public sealed record PagedResponse<T>(IReadOnlyList<T> Items, int PageNumber, int PageSize, int TotalCount)
{
    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);

    public bool HasPreviousPage => PageNumber > 1;

    public bool HasNextPage => PageNumber < TotalPages;
}
