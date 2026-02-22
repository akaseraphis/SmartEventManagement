namespace SmartEventSystem.Models
{
    public class Inquiry
    {
        public int InquiryId { get; set; }

        public string? Name { get; set; }

        public string? Email { get; set; }

        public string? Message { get; set; }

        public DateTime DateSubmitted { get; set; } = DateTime.Now;
    }
}
