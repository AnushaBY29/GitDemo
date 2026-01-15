namespace GitDemo.Models
{
    public class ErrorViewModel
    {
        public string? EmpId { get; set; }
        
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
