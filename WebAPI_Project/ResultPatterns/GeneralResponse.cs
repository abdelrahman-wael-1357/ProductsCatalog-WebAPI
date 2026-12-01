namespace WebAPI_Project.ResultPatterns
{
    public class GeneralResponse
    {
        public bool IsSuccess { get; set; }
        public dynamic? Data { get; set; }
    }
}
