using System;
using WebAPI_Project.Enums;

namespace WebAPI_Project.ResultPatterns
{
    public class OperationResult : OperationResultBase
    {
        private OperationResult(bool isSuccess, ErrorType errorType, string? errorMessage)
            : base(isSuccess, errorType, errorMessage)
        {
        }

        public static OperationResult Success()
        {
            return new OperationResult
            (
                isSuccess: true,
                errorType: ErrorType.None,
                errorMessage: null
            );
        }

        public static OperationResult Failure(ErrorType errorType, string errorMessage)
        {
            OperationResultValidator.ValidateFailureParameters(errorType, errorMessage);

            return new OperationResult
            (
                isSuccess: false,
                errorType: errorType,
                errorMessage: errorMessage
            );
        }
    }


    public class OperationResult<T> : OperationResultBase
    {
        public T? Data { get; }


        private OperationResult(bool isSuccess, T? data, ErrorType errorType, string? errorMessage)
            : base(isSuccess, errorType, errorMessage)
        {
            Data = data;
        }


        public static OperationResult<T> Success(T data)
        {
            return new OperationResult<T>
            (
                isSuccess: true,
                data: data,
                errorType: ErrorType.None,
                errorMessage: null
            );
        }

        public static OperationResult<T> Failure(ErrorType errorType, string errorMessage)
        {
            OperationResultValidator.ValidateFailureParameters(errorType, errorMessage);


            return new OperationResult<T>
            (
                data : default, // وضع القيمة الافتراضية
                isSuccess: false,
                errorType: errorType,
                errorMessage: errorMessage
            );
        }
    }


}