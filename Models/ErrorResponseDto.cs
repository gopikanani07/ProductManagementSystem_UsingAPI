namespace ProductManagementSystem_UsingAPI.Models
{
    public class ErrorResponseDto
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string ErrorCode { get; set; }
        public List<string> Errors { get; set; }
    }

}
