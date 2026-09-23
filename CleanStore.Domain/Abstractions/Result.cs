using System.Diagnostics.CodeAnalysis;

namespace CleanStore.Domain.Abstractions
{
    public class Result
    {
        protected Result(bool isSuccess, Error error)
        {
            switch (isSuccess)
            {
                case true when error != Error.None:
                    throw new InvalidOperationException("A result cannot be successful and contain an error.");
                case false when error == Error.None:
                    throw new InvalidOperationException("A result must contain an error if it is not successful.");
                default:
                    IsSuccess = isSuccess;
                    Error = error;
                    break;
            }
        }

        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;

        public Error Error { get; }

        public static Result Success() => new(true, Error.None);
        public static Result Failure(Error error) => new(false, error);

        public static Result<T> Success<T>(T value) => new(value, true, Error.None);
        public static Result<T> Failure<T>(Error error) => new(default!, false, error);

        public static Result<T> Create<T>(T? value) => value is not null ? Success(value) : Failure<T>(Error.None);
    }

    public class Result<T> : Result
    {
        private readonly T? _value;

        protected internal Result(T? value, bool isSuccess, Error error) : base(isSuccess, error) => _value = value;

        [NotNull]
        public T Value => _value! ?? throw new InvalidOperationException("Cannot access the value of a failed result.");

        public static implicit operator Result<T>(T? value) => Create(value);
    }
}
