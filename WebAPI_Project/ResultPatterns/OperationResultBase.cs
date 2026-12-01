namespace WebAPI_Project.ResultPatterns
{
    public abstract class OperationResultBase
    {
        public bool IsSuccess { get; }
        public ErrorType ErrorType { get; }
        public string? ErrorMessage { get; }

        protected OperationResultBase(bool isSuccess, ErrorType errorType, string? errorMessage)
        {
            IsSuccess = isSuccess;
            ErrorType = errorType;
            ErrorMessage = errorMessage;
        }
    }
}