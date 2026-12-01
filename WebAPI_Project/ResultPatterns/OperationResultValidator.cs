namespace WebAPI_Project.ResultPatterns
{
    public static class OperationResultValidator
    {
        public static void ValidateFailureParameters(ErrorType errorType, string errorMessage)
        {
            // التأكد من أن ErrorType هو قيمة صحيحة من الـ Enum
            if (!Enum.IsDefined(typeof(ErrorType), errorType))
            {
                throw new ArgumentOutOfRangeException(nameof(errorType));
            }
            // منع إرسال ErrorType.None في حالة الفشل
            if (errorType == ErrorType.None)
            {
                throw new ArgumentException("ErrorType cannot be 'None' for a failed operation.", nameof(errorType));
            }
            //  التأكد من وجود رسالة خطأ
            if (string.IsNullOrWhiteSpace(errorMessage))
            {
                throw new ArgumentException("ErrorMessage is required for a failed operation.", nameof(errorMessage));
            }
        }
    }
}